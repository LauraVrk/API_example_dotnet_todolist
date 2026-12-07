
using Microsoft.AspNetCore.Mvc;
using ToDoListModel.Models;
using System.Collections.Generic;

namespace ToDoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ToDoTasksController : ControllerBase // gebruik Base want werken niet niet meet een .cshtml 
    {
        // GET: api/ToDoTasks
        [HttpGet]
        public ActionResult<List<ToDoTask>> GetAll()
        {
            List<ToDoTask> tasks = ToDoTask.ReadAll();

            return Ok(tasks);
        }

        // GET: api/ToDoTasks/5
        [HttpGet("{id}")]
        public ActionResult<ToDoTask> Get(int id)
        {
            ToDoTask? task = ToDoTask.Read(id);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        // POST: api/ToDoTasks
        [HttpPost]
        public ActionResult<ToDoTask> Create(string description)
        {
            ToDoTask task = new ToDoTask(description);
            task.Create();

            return CreatedAtAction(nameof(Get), new { id = task.Id }, task);
        }

        // PUT: api/ToDoTasks/{id}/assign
        [HttpPut("{id}/assign")]
        // persoon assigne aan een task 
        public IActionResult AssignPerson(int id, string name)
        {
            ToDoTask? task = ToDoTask.Read(id);

            if (task == null)
                return NotFound();

            if (!task.AssignPerson(name))
                return BadRequest("Afgeronde taken kunnen niet worden toegewezen.");

            return Ok(task);
        }

        // PUT: api/ToDoTasks/{id}/finish
        [HttpPut("{id}/finish")]
        // taak afronden
        public IActionResult FinishTask(int id)
        {
            ToDoTask? task = ToDoTask.Read(id);

            if (task == null)
                return NotFound();

            task.FinishTask();

            return Ok(task);
        }

        // DELETE: api/ToDoTasks/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            ToDoTask? task = ToDoTask.Read(id);

            if (task == null)
                return NotFound();

            try
            {
                task.Delete();
                return NoContent();
            }
            catch (Exception exception)
            {
                return BadRequest(exception.Message);
            }
        }
    }
}
