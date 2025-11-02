using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;
using BLL.DTOs;
using BLL.Services;

namespace Travel_Planner_API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/booking")]
    public class BookingController : ApiController
    {
        // ---------- CRUD ----------
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = BookingServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = BookingServices.Get(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Booking not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(BookingDTO booking)
        {
            var data = BookingServices.Create(booking);
            return Request.CreateResponse(HttpStatusCode.Created, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, BookingDTO booking)
        {
            booking.Id = id;
            var data = BookingServices.Update(booking);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Booking not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = BookingServices.Delete(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Booking not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // ---------- FEATURE ----------
        [HttpGet]
        [Route("trip/{tripId}")]
        public HttpResponseMessage GetByTrip(int tripId)
        {
            var data = BookingServices.GetByTrip(tripId);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
