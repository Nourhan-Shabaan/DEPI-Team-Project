namespace DataAccess.Repositories.Classes
{
    public class BrandRepository : GenericRepository<Brand>, IBrandRepository
    {
        public BrandRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Brand?> GetByNameAsync(string name)
            => await _dbSet.FirstOrDefaultAsync(b => b.BrandName == name && !b.IsDeleted);
        //Eager
        public async Task<Brand?> GetWithModelsAsync(int id)
            => await _dbSet
                .Include(b => b.ProductModels.Where(m => !m.IsDeleted))
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);

        public async Task<IEnumerable<Brand>> GetAllWithModelsAsync()
            => await _dbSet
                .AsNoTracking()
                .Include(b => b.ProductModels.Where(m => !m.IsDeleted))
                .Where(b => !b.IsDeleted)
                .ToListAsync();
    }
}
