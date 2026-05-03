using Microsoft.EntityFrameworkCore;
using MatchUp.Core.Entities;
using MatchUp.DataAccess.Context;

namespace MatchUp.DataAccess.Repositories
{
    public class IlanRepository : IIlanRepository
    {
        private readonly AppDbContext _context;

        public IlanRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Ilan?> GetByIdAsync(int id)
        {
            return await _context.Ilanlar
                .Include(i => i.Kullanici)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<List<Ilan>> GetAllActiveAsync()
        {
            var now = DateTime.Now;
            return await _context.Ilanlar
                .Include(i => i.Kullanici)
                .Where(i => i.AktifMi && (!i.MacTarihi.HasValue || i.MacTarihi.Value >= now))
                .OrderByDescending(i => i.IlanTarihi)
                .ToListAsync();
        }

        public async Task<List<Ilan>> GetAllPastAsync()
        {
            var now = DateTime.Now;
            return await _context.Ilanlar
                .Include(i => i.Kullanici)
                .Where(i => i.AktifMi && i.MacTarihi.HasValue && i.MacTarihi.Value < now)
                .OrderByDescending(i => i.MacTarihi)
                .ToListAsync();
        }

        public async Task<List<Ilan>> SearchAsync(string? sehir, string? ilce, string? mevki, string? ilanTuru)
        {
            var now = DateTime.Now;
            var query = _context.Ilanlar
                .Include(i => i.Kullanici)
                .Where(i => i.AktifMi && (!i.MacTarihi.HasValue || i.MacTarihi.Value >= now))
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(sehir))
                query = query.Where(i => i.Sehir.Contains(sehir));

            if (!string.IsNullOrWhiteSpace(ilce))
                query = query.Where(i => i.Ilce != null && i.Ilce.Contains(ilce));

            if (!string.IsNullOrWhiteSpace(mevki))
                query = query.Where(i => i.ArananMevki != null && i.ArananMevki.Contains(mevki));

            if (!string.IsNullOrWhiteSpace(ilanTuru))
                query = query.Where(i => i.IlanTuru == ilanTuru);

            return await query.OrderByDescending(i => i.IlanTarihi).ToListAsync();
        }

        public async Task<List<Ilan>> GetByKullaniciIdAsync(int kullaniciId)
        {
            return await _context.Ilanlar
                .Include(i => i.Kullanici)
                .Where(i => i.KullaniciId == kullaniciId)
                .OrderByDescending(i => i.IlanTarihi)
                .ToListAsync();
        }

        public async Task AddAsync(Ilan ilan)
        {
            await _context.Ilanlar.AddAsync(ilan);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Ilan ilan)
        {
            _context.Ilanlar.Update(ilan);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(int id)
        {
            var ilan = await _context.Ilanlar.FindAsync(id);
            if (ilan != null)
            {
                ilan.AktifMi = false;
                await _context.SaveChangesAsync();
            }
        }
    }
}
