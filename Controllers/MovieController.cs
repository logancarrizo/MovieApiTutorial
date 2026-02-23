using Microsoft.AspNetCore.Mvc;
using MovieApiTutorial.Models;
using System.Collections.Generic;

namespace MovieApiTutorial.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MovieController : ControllerBase
    {
        private static readonly List<Movie> movies = new List<Movie>()
        {
            new Movie { Id=1, Name="Citizen Kane", Genre="Drama", Year=1941 },
            new Movie { Id=2, Name="The Wizard of Oz", Genre="Fantasy", Year=1939 }
        };

        // 1 GET /movie
        [HttpGet]
        public IActionResult GetAll() => Ok(movies);

        // 2 GET /movie/{name}
        [HttpGet("{name}")]
        public IActionResult GetByName(string name)
        {
            foreach (var m in movies)
                if (m.Name == name) return Ok(m);
            return BadRequest();
        }

        // 3 GET /movie/year?year=####
        [HttpGet("year/")]
        public IActionResult GetByYear(int year)
        {
            foreach (var m in movies)
                if (m.Year == year) return Ok(m);
            return BadRequest();
        }

        // 4 POST /movie
        [HttpPost]
        public IActionResult Create(Movie m)
        {
            movies.Add(m);
            return Ok(movies);
        }

        // 5 PUT /movie
        [HttpPut]
        public IActionResult Update(Movie m)
        {
            for (int i = 0; i < movies.Count; i++)
                if (movies[i].Id == m.Id)
                {
                    movies[i] = m;
                    return Ok(movies);
                }
            return BadRequest();
        }

        // 6 DELETE /movie/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            for (int i = 0; i < movies.Count; i++)
                if (movies[i].Id == id)
                {
                    movies.RemoveAt(i);
                    return Ok(movies);
                }
            return BadRequest();
        }
    }
}
