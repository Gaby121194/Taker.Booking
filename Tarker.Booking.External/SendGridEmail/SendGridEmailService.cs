using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Tarker.Booking.Aplication.External.SendGridEmail;

namespace Tarker.Booking.External.SendGripEmail
{
    public class SendGridEmailService : ISendGridEmailService
    {
        private readonly IConfiguration _configuration;

        public SendGridEmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> Execute(Domain.Models.SendGripEmail.SendGridEmailRequestModel model)
        {
            var key = _configuration["SendGridKey"];
            var api = "https://api.sendgrid.com/v3/mail/send";

            HttpClient client = new HttpClient();

            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + key);
            client.DefaultRequestHeaders.Add("Accept", "application/json");

            string email = JsonConvert.SerializeObject(model);

            var response = await client.PostAsync(api, new StringContent(email, Encoding.UTF8, "application/json"));
            
            if(response.IsSuccessStatusCode)
            {
                return true;
            }
            return false;
        }
    }
}
