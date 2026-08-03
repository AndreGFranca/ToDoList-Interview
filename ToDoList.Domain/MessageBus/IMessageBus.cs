using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.Domain.MessageBus
{
    public interface IMessageBus
    {
        Task Send<T>(BaseMessage message, string queueName, CancellationToken cancellationToken) where T : BaseMessage;
    }
}
