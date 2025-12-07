using AutoMapper;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public static class AutoMapperConfig
    {
        private static IMapper mapper;
        public static IMapper Mapper
        {
            get
            {
                if (mapper == null)
                {
                    throw new Exception("AutoMapper is not configured. Please call AutoMapperInitialize() before using the mapper.");
                }
                return mapper;
            }
        }
        public static void Initialize()
        { 
            var config = new MapperConfiguration(cfg =>
            {
                // Burada mapping profillerinizi ekleyin
                cfg.CreateMap<Todo, TodoDto>()
                    .ForMember(dest => dest.CategoryName,opt => opt.MapFrom(src => src.Category.Name));
                cfg.CreateMap<TodoCreateDto, Todo>();
                cfg.CreateMap<CategoryCreateDto, Category>();
                cfg.CreateMap<Category, CategoryDto>();
                cfg.CreateMap<TodoCreateDto, TodoDto>().ReverseMap();
                cfg.CreateMap<CategoryCreateDto, CategoryDto>();
            });
            mapper = config.CreateMapper();

        }
    }
}
