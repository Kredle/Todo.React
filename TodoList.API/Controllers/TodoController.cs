using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoList.API.Data.DTO;
using TodoList.API.Repositories;

namespace TodoList.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly ITodoRepository _repository;
        private readonly IMapper _mapper;

        public TodoController(ITodoRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var elements = await _repository.GetAllAsync();

            return Ok(_mapper.Map<List<TodoElementDTO>>(elements));
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var element = await _repository.GetByIdAsync(id);

            if (element == null) return NotFound();

            return Ok(_mapper.Map<TodoElementDTO>(element));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTodoElementRequestDTO dto)
        {
            var element = await _repository.CreateAsync(dto);

            var elementDTO = _mapper.Map<TodoElementDTO>(element);

            return CreatedAtAction(nameof(GetById), new { id = element.Id }, elementDTO);
        }


        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateTodoElementRequestDTO dto)
        {
            var element = await  _repository.UpdateAsync(id, dto);

            if (element == null) return NotFound();

            return Ok(_mapper.Map<TodoElementDTO>(element));
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var element = await _repository.DeleteAsync(id);

            if (element == null) return NotFound();

            return Ok(_mapper.Map<TodoElementDTO>(element));
        }
    }
}
