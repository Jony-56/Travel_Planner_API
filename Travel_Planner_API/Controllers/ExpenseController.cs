using System;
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
    [RoutePrefix("api/expense")]
    public class ExpenseController : ApiController
    {
        // ---------- CRUD ----------
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = ExpenseServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = ExpenseServices.Get(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Expense not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(ExpenseDTO exp)
        {
            var data = ExpenseServices.Create(exp);
            return Request.CreateResponse(HttpStatusCode.Created, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, ExpenseDTO exp)
        {
            exp.Id = id;
            var data = ExpenseServices.Update(exp);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Expense not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = ExpenseServices.Delete(id);
            if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "Expense not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // ---------- FEATURES ----------
        [HttpGet]
        [Route("trip/{tripId}")]
        public HttpResponseMessage GetByTrip(int tripId)
        {
            var data = ExpenseServices.GetByTrip(tripId);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("total/{tripId}")]
        public HttpResponseMessage GetTotalExpenses(int tripId)
        {
            var total = ExpenseServices.GetTotalExpenses(tripId);
            return Request.CreateResponse(HttpStatusCode.OK, new { TripId = tripId, TotalExpenses = total });
        }

        [HttpGet]
        [Route("range/{tripId}")]
        public HttpResponseMessage GetExpensesByDateRange(int tripId, DateTime start, DateTime end)
        {
            var data = ExpenseServices.GetByTripAndDateRange(tripId, start, end);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
