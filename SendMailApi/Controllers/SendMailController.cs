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
        public async Task<IActionResult> SendMail(SendMailDto sendMailDto)
        {
            try
            {
                var sendMail = await send.SendMail(sendMailDto);
                var saveMail = await send.SaveEmail (sendMailDto);


                if (saveMail is null || sendMail is null)
                {
                    return StatusCode(404, new { sendMail, saveMail });
                }
                return StatusCode(201, new { sendMail, saveMail });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { ex.Message});
            }
          
         
        }
    }
}
