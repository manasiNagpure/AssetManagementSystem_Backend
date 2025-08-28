using AssetManagementSystem.Exceptions;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using AssetManagementSystem.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementSystem.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<int, AssetCategory> _repo;

        public CategoryService(IRepository<int, AssetCategory> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<AssetCategory>> GetCategories(int pageNumber, int pageSize)
        {
            var categories = await _repo.GetPaged(pageNumber, pageSize);
            if (!categories.Any())
                throw new NoEntriesException();
            return categories;
        }

        public async Task<AssetCategory> AddCategory(AssetCategory category)
        {
            var all = await _repo.GetAll();
            if (all.Any(c => c.CategoryName == category.CategoryName))
                throw new DuplicateRequestException("Category name already exists.");
            return await _repo.Add(category);
        }

        public async Task<AssetCategory> UpdateCategory(int id, AssetCategory cat)
        {
            return await _repo.Update(id, cat);
        }


        public async Task<AssetCategory> DeleteCategory(int id)
        {
            var existing = await _repo.GetById(id);
            if (existing == null)
                throw new NotFoundException();

            return await _repo.Delete(id);
        }

        public async Task<AssetCategory> GetCategoryById(int id)
        {
            var cat = await _repo.GetById(id);
            if (cat == null) throw new NotFoundException();
            return cat;
        }

        public async Task<AssetCategory> GetCategoryByName(string name)
        {
            var catRepo = _repo as CategoryRepository;
            var cat = await catRepo.GetByName(name);
            if (cat == null) throw new NotFoundException();
            return cat;
        }

    }
}
