using Microsoft.EntityFrameworkCore;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Entities;
using NexusCRM.Domain.Enums;
using NexusCRM.Infrastructure.Persistence;

namespace NexusCRM.Infrastructure.Services;

public class AiAssistantService(NexusCrmDbContext db, IGeminiService geminiService, ITenantProvider tenantProvider) : IAiAssistantService
{
    public async Task<AiChatResponseDto> ChatAsync(AiChatRequestDto request, CancellationToken ct = default)
    {
        var userId = tenantProvider.GetUserId() ?? throw new InvalidOperationException("Butuh User Context.");
        var companyId = tenantProvider.GetCompanyId() ?? throw new InvalidOperationException("Butuh Company Context.");

        // 1. Buat atau ambil Conversation (Kita gunakan 1 conversation aktif per sesi chat sederhana)
        var conversation = await db.AiConversations
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ContextType == request.ContextType && c.ContextId == request.ContextId, ct);
        
        if (conversation == null)
        {
            conversation = new AiConversation
            {
                CompanyId = companyId,
                UserId = userId,
                ContextType = request.ContextType,
                ContextId = request.ContextId,
                Title = "Chat dengan AI"
            };
            db.AiConversations.Add(conversation);
            await db.SaveChangesAsync(ct);
        }

        // 2. Simpan pesan User ke Database
        db.AiMessages.Add(new AiMessage { ConversationId = conversation.Id, Role = AiMessageRole.User, Content = request.Message });
        await db.SaveChangesAsync(ct);

        // 3. Bangun Prompt (System Prompt + CRM Context)
        var systemPrompt = "Anda adalah NexusCRM AI Assistant, asisten cerdas untuk tim Sales dan Customer Service. " +
                           "Jawab dengan profesional, ringkas, dan gunakan bahasa Indonesia. " +
                           "Jangan pernah memberikan saran yang melanggar hukum atau etika bisnis.";

        var contextData = await BuildContextAsync(request.ContextType, request.ContextId, ct);
        
        // Ambil histori chat sebelumnya (maksimal 5 pesan terakhir)
        var history = await db.AiMessages
            .Where(m => m.ConversationId == conversation.Id)
            .OrderByDescending(m => m.CreatedAt)
            .Take(5)
            .OrderBy(m => m.CreatedAt)
            .Select(m => $"{m.Role}: {m.Content}")
            .ToListAsync(ct);

        var finalPrompt = $"{systemPrompt}\n\n{contextData}\n\nRiwayat Percakapan:\n{string.Join("\n", history)}\n\nUser: {request.Message}\nAssistant:";

        // 4. Panggil Gemini API
        var aiReply = await geminiService.GenerateContentAsync(finalPrompt, ct);

        // 5. Simpan balasan AI ke Database
        db.AiMessages.Add(new AiMessage { ConversationId = conversation.Id, Role = AiMessageRole.Assistant, Content = aiReply });
        await db.SaveChangesAsync(ct);

        return new AiChatResponseDto
        {
            Reply = aiReply,
            ConversationId = conversation.Id
        };
    }

    private async Task<string> BuildContextAsync(string? contextType, Guid? contextId, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(contextType) || !contextId.HasValue) return string.Empty;

        // Injeksi data CRM sesuai konteks, menggunakan filter tenant otomatis
        if (contextType == "Lead")
        {
            var lead = await db.Leads.AsNoTracking().FirstOrDefaultAsync(l => l.Id == contextId, ct);
            if (lead != null)
            {
                return $"[KONTEKS DATA LEAD]\nNama: {lead.FirstName} {lead.LastName}\nPerusahaan: {lead.CompanyName}\nEmail: {lead.Email}\nPhone: {lead.Phone}\nStatus: {lead.Status}\nSkor Lead: {lead.Score} (Rating: {lead.Rating})\nEstimasi Nilai: Rp {lead.EstimatedValue:N0}\nCatatan: {lead.Notes}";
            }
        }
        else if (contextType == "Customer")
        {
            var customer = await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == contextId, ct);
            if (customer != null)
            {
                return $"[KONTEKS DATA CUSTOMER]\nNama: {customer.Name}\nIndustri: {customer.Industry}\nEmail: {customer.Email}\nStatus: {customer.Status}";
            }
        }

        return string.Empty;
    }
}