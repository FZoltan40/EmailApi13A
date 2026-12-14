using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Http.HttpResults;
using MimeKit;
using MimeKit.Text;
using SendMailApi.Models;
using SendMailApi.Models.DTOs;
using SendMailApi.Services.Interfaces;

namespace SendMailApi.Services
{
    public class Send : ISend
    {
        private readonly IConfiguration _configuration;
        private readonly SendMailContext sendMailContext;

        public Send(IConfiguration configuration, SendMailContext sendMailContext)
        {
            _configuration = configuration;
            this.sendMailContext = sendMailContext;
        }

        public async Task<object> SaveEmail(SendMailDto sendMailDto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sendMailDto.To) ||
                    string.IsNullOrWhiteSpace(sendMailDto.Subject) ||
                    string.IsNullOrWhiteSpace(sendMailDto.Body))
                {
                    return "A címzett, a tárgy és az üzenet megadása kötelező." ;
                }

                var email = new Email 
                {
                    Id = Guid.NewGuid(),
                    ToEmail = sendMailDto.To,
                    Subject = sendMailDto.Subject,
                    Body = sendMailDto.Body,
                    RegTime = DateTime.Now
                };

                await sendMailContext.Emails.AddAsync(email);
                await sendMailContext.SaveChangesAsync();
                return "Sikeres mentés" ;

            }
            catch (Exception ex)
            {
                return ex.Message ;
            }
        }

        public async Task<object> SendMail(SendMailDto sendMailDto)
        {
            try
            {
                var email = new MimeMessage();

                email.From.Add(MailboxAddress.Parse(_configuration.GetSection("EmailSettings:EmailUserName").Value!));
                email.To.Add(MailboxAddress.Parse(sendMailDto.To));
                email.Subject = sendMailDto.Subject;
                email.Body = new TextPart(TextFormat.Html) { Text = sendMailDto.Body };

                using var smtp = new SmtpClient();

                smtp.Connect(_configuration.GetSection("EmailSettings:EmailHost").Value!, 587, SecureSocketOptions.StartTls);
                smtp.Authenticate(_configuration.GetSection("EmailSettings:EmailUserName").Value!, _configuration.GetSection("EmailSettings:EmailPassword").Value!);
                smtp.Send(email);

                smtp.Disconnect(true);

                return "Sikeres küldés" ;
            }
            catch (Exception ex)
            {
                return ex.Message ;
            }

        }
    }
}
