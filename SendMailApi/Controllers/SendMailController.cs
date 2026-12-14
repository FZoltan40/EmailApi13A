using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendMailApi.Models.DTOs;
using SendMailApi.Services.Interfaces;

namespace SendMailApi.Controllers
{
    [Route("mail")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend send;

        public SendMailController(ISend send)
        {
            this.send = send;
        }

        [HttpPost("send")]
        public IActionResult SendMail(SendMailDto sendMailDto)
        {
            send.SendMail(sendMailDto);
            return StatusCode(201,new {message = "Sikeres küldés"});
        }
    }
}
