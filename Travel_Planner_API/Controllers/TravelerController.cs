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
    [RoutePrefix("api/traveler")]
    public class TravelerController : ApiController
    {
        // ---------- CRUD ----------
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = TravelerServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = TravelerServices.Get(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Traveler not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(TravelerDTO traveler)
        {
            if (traveler == null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");

            var data = TravelerServices.Create(traveler);
            return Request.CreateResponse(HttpStatusCode.Created, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, TravelerDTO traveler)
        {
            traveler.Id = id;
            var data = TravelerServices.Update(traveler);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Traveler not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = TravelerServices.Delete(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Traveler not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // ---------- EXTRA FEATURE ----------
        [HttpGet]
        [Route("{travelerId}/trips")]
        public HttpResponseMessage GetTravelerTrips(int travelerId)
        {
            var data = TravelerServices.GetTravelerTrips(travelerId);
            if (data == null || data.Count == 0)
                return Request.CreateResponse(HttpStatusCode.NotFound, "No trips found for traveler.");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
