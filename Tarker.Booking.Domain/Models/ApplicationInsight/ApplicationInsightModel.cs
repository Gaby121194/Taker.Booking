using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Domain.Models.ApplicationInsight
{
    public class ApplicationInsightModel
    {

        public ApplicationInsightModel(string type, string detail, string content)
        {
            Id = Guid.NewGuid().ToString();
            Type = type;
            Detail = detail;
            Content = content;
        }
        public string Id { get; set; }

        public string Type { get; set; }

        public string Detail { get; set; }

        public string Content { get; set; }
    }
}
