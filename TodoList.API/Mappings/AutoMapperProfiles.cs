using AutoMapper;
using TodoList.API.Data.DTO;
using TodoList.API.Data.Models;

namespace TodoList.API.Mappings
{
    public class AutoMapperProfiles: Profile
    {
        public AutoMapperProfiles() {

            CreateMap<TodoElement, TodoElementDTO>().ReverseMap();
            CreateMap<TodoElement, CreateTodoElementRequestDTO>().ReverseMap();
            CreateMap<TodoElement, UpdateTodoElementRequestDTO>().ReverseMap();

        }
    }
}
