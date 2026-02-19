using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Task.API.Models;

namespace Task.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        //CREATE  --> POST
        //READ  --> GET
        //UPDATE --> PUT
        //DELETE --> DELETE

        // In memory storage for simplicity
        private static readonly List<TodoItem> _todoItems = [];

        // Get api/task
        [HttpGet]
        public  ActionResult<IEnumerable<TodoItem>> Get()
        {
            return (_todoItems);
        }
        //Get api/task/{id}
        [HttpGet("{id}")]
        public  ActionResult<TodoItem> Get(int id)
        {
            var item = _todoItems.FirstOrDefault(t => t.Id == id);
            if (item == null)
            {
                return null;
            }
            return item;
        }
        //POST api/task
        public ActionResult Post([FromBody] TodoItem todoItem)
        {
            _todoItems.Add(todoItem);
            return CreatedAtAction(nameof(Get), new { id = todoItem.Id }, todoItem);
        }

        //PUT api/task/{id}

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] TodoItem todoItem)
        {
            if( id != todoItem.Id)
            {
                return BadRequest();
            }
            var todoItemUpdate = _todoItems.FirstOrDefault(t => t.Id == id);
            if(todoItemUpdate == null)
            {
                return NotFound();
            }
            todoItemUpdate.Title = todoItem.Title;
            todoItemUpdate.Description = todoItem.Description;
            todoItemUpdate.IsCompleted = todoItem.IsCompleted;
            return NoContent();
        }
        //DELETE api/tasks/{id}
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var todoItem = _todoItems.FirstOrDefault(t => t.Id == id);
            if (todoItem == null)
            {
                return NotFound();
            }
            _todoItems.Remove(todoItem);
            return NoContent();
        }
    }
}
