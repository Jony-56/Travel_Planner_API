using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;
using BLL.DTOs;
using BLL.Services;
using System.Collections.Generic;

namespace Travel_Planner_API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/destination")]
    public class DestinationController : ApiController
    {
        // ---------- CRUD ----------
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = DestinationServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = DestinationServices.Get(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Destination not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(DestinationDTO dest)
        {
            var data = DestinationServices.Create(dest);
            return Request.CreateResponse(HttpStatusCode.Created, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, DestinationDTO dest)
        {
            dest.Id = id;
            var data = DestinationServices.Update(dest);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Destination not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = DestinationServices.Delete(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Destination not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // ---------- FEATURES ----------
        [HttpGet]
        [Route("country/{country}")]
        public HttpResponseMessage GetByCountry(string country)
        {
            var data = DestinationServices.GetDestinationsByCountry(country);
            if (data == null || data.Count == 0)
                return Request.CreateResponse(HttpStatusCode.NotFound, "No destinations found for this country");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("cheapest")]
        public HttpResponseMessage GetCheapestDestination()
        {
            var data = DestinationServices.GetCheapestDestination();
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "No destinations available");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
