using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mango.MessageBus
{
    public class MessageBus : IMessageBus
    {
        /* Service Bus: Queue -> shared access policies, use primary connection string */
        private string connectionString = "";
        public async Task PublishMesage(string queue_topic_Name, object message)
        {
            await using var client = new ServiceBusClient(connectionString);
            ServiceBusSender sender = client.CreateSender(queue_topic_Name);
            var jsonMessasge = JsonConvert.SerializeObject(message);

            ServiceBusMessage busMessage = new ServiceBusMessage(jsonMessasge);
            await sender.SendMessageAsync(busMessage);
        }
    }
}
