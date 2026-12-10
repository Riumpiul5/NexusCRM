window.aiContextType = null;
window.aiContextId = null;

function toggleAiChat() {
    const win = document.getElementById('aiChatWindow');
    win.classList.toggle('open');
    if (win.classList.contains('open')) {
        document.getElementById('aiChatInput').focus();
    }
}

function handleAiChatKeyPress(e) {
    if (e.key === 'Enter') {
        sendAiMessage();
    }
}

async function sendAiMessage() {
    const input = document.getElementById('aiChatInput');
    const message = input.value.trim();
    if (!message) return;

    const chatBox = document.getElementById('aiChatMessages');
    const sendBtn = document.getElementById('aiSendBtn');

    // Tampilkan pesan user
    appendMessage('user', message);
    input.value = '';
    sendBtn.disabled = true;

    // Tampilkan loading bubble
    const loadingId = 'loading-' + Date.now();
    const loadingDiv = document.createElement('div');
    loadingDiv.className = 'ai-msg assistant';
    loadingDiv.id = loadingId;
    loadingDiv.innerHTML = '<em>Sedang berpikir...</em>';
    chatBox.appendChild(loadingDiv);
    chatBox.scrollTop = chatBox.scrollHeight;

    try {
        const res = await fetch('/api/ai/chat', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ 
                message: message,
                contextType: window.aiContextType || null,
                contextId: window.aiContextId || null
            })
        });

        const data = await res.json();
        document.getElementById(loadingId).remove();

        if (res.ok) {
            appendMessage('assistant', data.reply);
        } else {
            appendMessage('assistant', '⚠️ Error: ' + (data.error || 'Gagal memproses AI'));
        }
    } catch (err) {
        document.getElementById(loadingId).remove();
        appendMessage('assistant', '⚠️ Gagal terhubung ke server.');
    } finally {
        sendBtn.disabled = false;
    }
}

function appendMessage(role, text) {
    const chatBox = document.getElementById('aiChatMessages');
    const div = document.createElement('div');
    div.className = `ai-msg ${role}`;
    div.innerText = text;
    chatBox.appendChild(div);
    chatBox.scrollTop = chatBox.scrollHeight;
}