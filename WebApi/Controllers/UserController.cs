using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using BusinessEntities;
using Core.Services.Users;
using WebApi.Models.Users;

namespace WebApi.Controllers
{
    [RoutePrefix("users")]
    public class UserController : BaseApiController
    {
        private readonly ICreateUserService _createUserService;
        private readonly IDeleteUserService _deleteUserService;
        private readonly IGetUserService _getUserService;
        private readonly IUpdateUserService _updateUserService;

        public UserController(ICreateUserService createUserService, IDeleteUserService deleteUserService, IGetUserService getUserService, IUpdateUserService updateUserService)
        {
            _createUserService = createUserService;
            _deleteUserService = deleteUserService;
            _getUserService = getUserService;
            _updateUserService = updateUserService;
        }

        [Route("")]
        [HttpPost]
        public HttpResponseMessage CreateUser([FromBody] UserModel model)
        {
            var userId = Guid.NewGuid();
            var user = _createUserService.Create(userId, model.Name, model.Email, model.Type, model.AnnualSalary, model.Tags);
            return Found(new UserData(user)); // UserData should include the GUID
        }

        [Route("{userId:guid}")]
        [HttpPut]
        public HttpResponseMessage UpdateUser(Guid userId, [FromBody] UserModel model)
        {
            var user = _getUserService.GetUser(userId);
            if (user == null)
            {
                return DoesNotExist();
            }
            _updateUserService.Update(user, model.Name, model.Email, model.Type, model.AnnualSalary, model.Tags);
            if (user == null)
            {
                // Fix: Return a proper HttpResponseMessage instead of NotFoundResult
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }
            return Found(new UserData(user));
        }

        [Route("{userId:guid}")]
        [HttpDelete]
        public HttpResponseMessage DeleteUser(Guid userId)
        {
            var user = _getUserService.GetUser(userId);
            if (user == null)
            {
                return DoesNotExist();
            }
            _deleteUserService.Delete(user);
            return Found();
        }

        // Replace the line causing the error in the GetUser method:
        [Route("{userId:guid}")]
        [HttpGet]
        public HttpResponseMessage GetUser(Guid userId)
        {
            var user = _getUserService.GetUser(userId);
            if (user == null)
            {
                // Fix: Return a proper HttpResponseMessage instead of NotFoundResult
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }
            return Found(new UserData(user));
        }

        [Route("list")]
        [HttpGet]
        public HttpResponseMessage GetAllUsers()
        {
            var users = _getUserService.GetUsers()
                .Select(u => new UserData(u))
                .ToList();

            return Found(users);
        }

        [Route("clear")]
        [HttpDelete]
        public HttpResponseMessage DeleteAllUsers()
        {
            _deleteUserService.DeleteAll();
            return Found();
        }

        [Route("list/tag")]
        [HttpGet]
        public HttpResponseMessage GetUsersByTag(string tag)
        {
            var users = _getUserService.GetUsers()
                .Where(u => u.Tags != null && u.Tags.Contains(tag))
                .Select(u => new UserData(u))
                .ToList();

            return Found(users);
        }
    }
}