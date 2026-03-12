using Microsoft.AspNetCore.Mvc.Rendering;

namespace QuanLyAnNinhTratTu.Services
{
    public interface IDanhMucService
    {
        // ====== ĐỊA LÝ ======
        Task<List<SelectListItem>> GetTinhsAsync();
        Task<List<SelectListItem>> GetXasByTinhAsync(int tinhId);

        // ====== VỤ VIỆC ======
        Task<List<SelectListItem>> GetNhomVuViecsAsync();
        Task<List<SelectListItem>> GetTenVuViecsByNhomAsync(int nhomId);

        // ====== ĐƠN VỊ ======
        Task<List<SelectListItem>> GetDonVisAsync();
        Task<List<SelectListItem>> GetDonVisByCapAsync(string cap);

        // ====== NGHIỆP VỤ ======
        Task<List<SelectListItem>> GetBienPhapXuLysAsync();
        Task<List<SelectListItem>> GetKetQuaXuLyVuViecsAsync();
        Task<List<SelectListItem>> GetNguonTinsAsync();
        Task<List<SelectListItem>> GetThuDoansAsync();
        Task<List<SelectListItem>> GetLoaiTaiSansAsync();
        Task<List<SelectListItem>> GetQuocTichsAsync();
        Task<List<SelectListItem>> GetNgheNghiepsAsync();
        Task<List<SelectListItem>> GetBienPhapNganChansAsync();
        Task<List<SelectListItem>> GetKetQuaXuLyDoiTuongsAsync();
        Task<List<SelectListItem>> GetLyDoDinhChisAsync();
    }
}
