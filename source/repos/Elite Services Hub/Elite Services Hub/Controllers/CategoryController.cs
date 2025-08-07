// CategoryService.cs
using Elite_Services_Hub.Extensions;
using Elite_Services_Hub.Mapper;
using Elite_Services_Hub.Services.Interface.IService;
using Elite_Services_Hub.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Elite_Services_Hub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("GetCategorys")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _categoryService.GetAllCategoriesAsync();
            return Ok(result);
        }

        [HttpGet("GetCategorys By/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _categoryService.GetCategoryByIdAsync(id);
            return Ok(result);
        }

        [HttpPost("Create Catagory")]
        public async Task<IActionResult> Create([FromBody] CategoryViewModel model)
        {
          
            model.CategoryId = Guid.NewGuid();
            model.CreatedAt = DateTime.UtcNow;
            var adminId = User.GetUserId(); // ✅ Get adminId from JWT
            if (string.IsNullOrEmpty(adminId))
                return BadRequest("Admin ID missing");

            var result = await _categoryService.CreateCategoryAsync(model, adminId); // ✅ CORRECTED LINE

            return result ? Ok("Category Created") : BadRequest("Creation Failed");
        }



        [HttpPut("UpdateCategorys By/{id}")]
        public async Task<IActionResult> Update(CategoryViewModel model)
        {
            var result = await _categoryService.UpdateCategoryAsync(model);
            return result ? Ok("Category Updated") : NotFound("Category not found");
        }

        [HttpDelete("Delete Category By /{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _categoryService.DeleteCategoryAsync(id);
            return result ? Ok("Category Deleted") : NotFound("Category not found");
        }
    }
}









/*
using Elite_Services_Hub.Model;
using Elite_Services_Hub.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Elite_Services_Hub.Services
{
    public class CategoryServices 
    {
        private readonly ApplicationDbContext _context;

        public CategoryServices(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("AddCategory")]
        public async Task<CategoryViewModel> AddCategoryAsync(CategoryViewModel model)
        {
            var category = new Category
            {
                CategoryId = Guid.NewGuid(),
                CategoryName = model.CategoryName,
                CreatedAt = DateTime.UtcNow,
                AdminId = model.AdminId
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            model.CategoryId = category.CategoryId;
            model.CreatedAt = category.CreatedAt;
            return model;
        }

        [HttpGet("GetAllCategory")]
        public async Task<IEnumerable<CategoryViewModel>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .Select(c => new CategoryViewModel
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    CreatedAt = c.CreatedAt,
                    AdminId = c.AdminId
                }).ToListAsync();
        }

        [HttpGet("GetAllCategoryById")]
        public async Task<CategoryViewModel> GetCategoryByIdAsync(Guid categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null) return null;

            return new CategoryViewModel
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CreatedAt = category.CreatedAt,
                AdminId = category.AdminId
            };
        }

        [HttpDelete("DeleteCategoryById")]
        public async Task<bool> DeleteCategoryAsync(Guid categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null) return false;

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }

        [HttpPut("updateCategoryById")]
       
        public async Task<CategoryViewModel> UpdateCategoryAsync(CategoryViewModel model)
        {
            var category = await _context.Categories.FindAsync(model.CategoryId);
            if (category == null) return null;

            category.CategoryName = model.CategoryName;
            await _context.SaveChangesAsync();

            return model;
        }
    }
}*/
