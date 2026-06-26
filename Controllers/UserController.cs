using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Isuv.Services.Shared.Authorization;
using System.Net;
using Isuv.Services.Shared.Services;
using Isuv.ManagementApp.Data;

namespace Isuv.ManagementApp.Controllers
{
    [Route(ControllerRoutes.User.Base)]
    [Authorize(Roles = Roles.Users, AuthenticationSchemes = AuthenticationSchemas.Default)]
    [ApiController]
    public class UserController : ControllerBase
    {
        public UserController()
        {

        }

        [HttpGet(ControllerRoutes.User.SSPI_Login_suffix)]
        public ActionResult<string> NegotiateLogin()
        {
            return StatusCode((int)HttpStatusCode.OK);
        }
    }
}
