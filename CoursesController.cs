using CoursesApi.Data;
using CoursesApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoursesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext context;

        public CoursesController(AppDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var courses = context.Courses.ToList();

            if (courses.Count > 0)
                return Ok(courses);          

            return NotFound();               
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCourse(int id)
        {
            var course = context.Courses.FirstOrDefault(c => c.ID == id);

            if (course == null)
                return NotFound();           // 404

            context.Courses.Remove(course);
            context.SaveChanges();

            return Ok(context.Courses.ToList());   // 200 + list
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Course course)
        {
            if (id != course.ID)
                return BadRequest();        

            var oldCourse = context.Courses.FirstOrDefault(c => c.ID == id);

            if (oldCourse == null)
                return NotFound();           

            oldCourse.Crs_name = course.Crs_name;
            oldCourse.crs_desc = course.crs_desc;
            oldCourse.Duration = course.Duration;
            oldCourse.DepartmentID = course.DepartmentID;
            context.SaveChanges();

            return NoContent();              
        }

        [HttpPost]
        public IActionResult Post(Course course)
        {
            if (course == null)
                return BadRequest();        

            context.Courses.Add(course);
            context.SaveChanges();

            return StatusCode(201, course);  
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var course = context.Courses.FirstOrDefault(c => c.ID == id);

            if (course == null)
                return NotFound();           

            return Ok(course);               
        }

        [HttpGet("name/{name}")]
        public IActionResult couseByName(string name)
        {
            var course = context.Courses.FirstOrDefault(c => c.Crs_name == name);

            if (course == null)
                return NotFound();           

            return Ok(course);              
        }
    }
}
