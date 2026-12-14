using SendMailApi.Models.DTOs;

namespace SendMailApi.Services.Interfaces
{
    public interface ISend
    {
        void SendMail(SendMailDto sendMailDto);
    }
}
