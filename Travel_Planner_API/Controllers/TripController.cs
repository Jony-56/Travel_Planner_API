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
    [RoutePrefix("api/trip")]
    public class TripController : ApiController
    {
        // ---------- CRUD ----------
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = TripServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = TripServices.Get(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Trip not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(TripDTO trip)
        {
            var data = TripServices.Create(trip);
            return Request.CreateResponse(HttpStatusCode.Created, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, TripDTO trip)
        {
            trip.Id = id;
            var data = TripServices.Update(trip);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Trip not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = TripServices.Delete(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Trip not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // ---------- FEATURES ----------
        [HttpGet]
        [Route("summary/{id}")]
        public HttpResponseMessage GetSummary(int id)
        {
            var result = TripServices.GetTripSummary(id);
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpGet]
        [Route("duration/{id}")]
        public HttpResponseMessage GetDuration(int id)
        {
            int days = TripServices.GetTripDuration(id);
            return Request.CreateResponse(HttpStatusCode.OK, new { TripId = id, Duration = days });
        }

        [HttpGet]
        [Route("cost/{id}")]
        public HttpResponseMessage GetTotalCost(int id)
        {
            decimal total = TripServices.GetTripTotalCost(id);
            return Request.CreateResponse(HttpStatusCode.OK, new { TripId = id, TotalCost = total });
        }

        [HttpGet]
        [Route("{id}/destinations")]
        public HttpResponseMessage GetTripDestinations(int id)
        {
            var data = TripServices.GetTripDestinations(id);
            if (data == null || data.Count == 0)
                return Request.CreateResponse(HttpStatusCode.NotFound, "No destinations found for this trip");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
