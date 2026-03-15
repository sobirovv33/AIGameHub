using Microsoft.AspNetCore.SignalR;

namespace AIGameHubApp.Hubs
{
    public class AuraHub : Hub
    {
        // Когда школьник сканирует ауру и отправляет данные
        public async Task SendAuraUpdate(string userName, string role, string color, string emotion)
        {
            // Рассылаем всем (особенно на главный экран)
            await Clients.All.SendAsync("ReceiveAura", userName, role, color, emotion);
        }

        // Для уведомления о новом подключении
        public async Task JoinSession(string userName)
        {
            await Clients.All.SendAsync("UserJoined", userName);
        }
    }
}
