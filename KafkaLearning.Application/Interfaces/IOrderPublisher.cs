using KafkaLearning.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KafkaLearning.Application.Interfaces
{
    public interface IOrderPublisher
    {
        Task PublishAsync(string eventType, string payload);
    }
}
