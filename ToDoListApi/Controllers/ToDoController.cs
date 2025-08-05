using Microsoft.AspNetCore.Mvc;
using ToDoListApi.Models;

namespace ToDoListApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : Controller
    {
        private static List<TodoItem> toDos = new List<TodoItem>();
        private static int nextId = 0;
        private static List<string> categories = new List<string>
        {
            "Work",
            "Personal",
            "Shopping",
            "Health"
        };

        [HttpGet("categories")]
        public IActionResult GetCategories()
        {
            return Ok(categories);
        }

        [HttpPost("addCategories")]
        public IActionResult AddCategory([FromBody] CategoryDto dto)
        {
            string newCategory = dto.NewCategory;
            if (!categories.Contains(newCategory, StringComparer.OrdinalIgnoreCase))
            {
                categories.Add(newCategory);
                return Ok(categories);
            }

            return BadRequest("Category already exists.");
        }

        [HttpGet]
        public IActionResult GetAllTodos()
        {
            Console.WriteLine(" GET called");
            return Ok(toDos);
        }

        [HttpPost]
        public IActionResult CreateTodo(TodoItem todo)
        {
            var item = new TodoItem
            {
                Id = nextId++,
                TodoText = todo.TodoText,
                Category = todo.Category,  // ✅ Add this line
                Completed = false,
                CreatedDateTime = DateTime.UtcNow
            };
            toDos.Add(item);
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTodo(int id)
        {
            var item = toDos.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            toDos.Remove(item);
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTodo(int id, TodoItem updatedItem)
        {
            var todoItem = toDos.FirstOrDefault(i => i.Id == id);
            if (todoItem == null)
            {
                return NotFound();
            }

            // Only update the 'Completed' status
            todoItem.Completed = updatedItem.Completed;
            //toDos.Add(todoItem);

            return Ok(todoItem);
        }

        [HttpDelete("category/{category}")]
        public IActionResult DeleteCategory(string category)
        {
            if (categories.Contains(category))
            {
                categories.Remove(category);
                return Ok();
            }
            else
            {
                return NotFound("Category not found...");
            }

        }

        [HttpPut("UpdateTodoTask/{id}")]
        public IActionResult UpdateTodoTask(int id, TodoItem updatedItem)
        {
            var todoItem = toDos.FirstOrDefault(i => i.Id == id);
            if (todoItem == null)
            {
                return NotFound();
            }

            todoItem.TodoText = updatedItem.TodoText;
            todoItem.Category = updatedItem.Category;
            todoItem.Completed = updatedItem.Completed;

            return Ok(todoItem);
        }

    }

    public class CategoryDto
    {
        public string NewCategory { get; set; }
    }
}

