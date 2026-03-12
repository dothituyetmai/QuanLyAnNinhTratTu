using QuanLyAnNinhTratTu.Data;
using QuanLyAnNinhTratTu.Models;

namespace QuanLyAnNinhTratTu.Services
{
    /// <summary>
    /// Seeds dữ liệu danh mục hành chính Việt Nam mới nhất
    /// (34 tỉnh/thành sau sắp xếp theo NQ Quốc hội 12/6/2025, hiệu lực 1/7/2025)
    /// </summary>
    public static class DanhMucSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Seed theo tên - bỏ qua nếu đã có, thêm nếu còn thiếu
            var existingNames = context.DmTinhs
                .Select(t => t.TenTinh!.ToLower()).ToHashSet();

            await SeedTinhAsync(context, existingNames);
            await SeedLoaiTuLieuAsync(context);
            await SeedDonViAsync(context);
        }

        private static async Task SeedTinhAsync(ApplicationDbContext context, HashSet<string> existingNames)
        {
            var allTinhs = new List<DmTinh>
            {
                // ==========================================
                // 6 THÀNH PHỐ TRỰC THUỘC TRUNG ƯƠNG
                // ==========================================
                new() { TenTinh = "Thành phố Hà Nội",            trang_thai = "active", ngay_tao = DateTime.Now,
                        GhiChu = "Không thay đổi" },
                new() { TenTinh = "Thành phố Hồ Chí Minh",       trang_thai = "active", ngay_tao = DateTime.Now,
                        GhiChu = "Sáp nhập: Bà Rịa - Vũng Tàu + TP.HCM" },
                new() { TenTinh = "Thành phố Hải Phòng",          trang_thai = "active", ngay_tao = DateTime.Now,
                        GhiChu = "Sáp nhập: Hải Dương + Hải Phòng" },
                new() { TenTinh = "Thành phố Đà Nẵng",            trang_thai = "active", ngay_tao = DateTime.Now,
                        GhiChu = "Sáp nhập: TT-Huế (cũ) + Đà Nẵng" },
                new() { TenTinh = "Thành phố Cần Thơ",            trang_thai = "active", ngay_tao = DateTime.Now,
                        GhiChu = "Sáp nhập: Long An + Cần Thơ" },
                new() { TenTinh = "Thành phố Huế",                trang_thai = "active", ngay_tao = DateTime.Now,
                        GhiChu = "Không thay đổi" },

                // ==========================================
                // 28 TỈNH (theo thứ tự địa lý Bắc → Nam)
                // ==========================================

                // Miền Bắc
                new() { TenTinh = "Tỉnh Cao Bằng",          trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Không thay đổi" },
                new() { TenTinh = "Tỉnh Lạng Sơn",          trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Không thay đổi" },
                new() { TenTinh = "Tỉnh Quảng Ninh",         trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Không thay đổi" },
                new() { TenTinh = "Tỉnh Điện Biên",          trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Không thay đổi" },
                new() { TenTinh = "Tỉnh Lai Châu",           trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Không thay đổi" },
                new() { TenTinh = "Tỉnh Sơn La",             trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Không thay đổi" },
                new() { TenTinh = "Tỉnh Tuyên Quang",        trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Hà Giang + Tuyên Quang" },
                new() { TenTinh = "Tỉnh Lào Cai",            trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Yên Bái + Lào Cai" },
                new() { TenTinh = "Tỉnh Thái Nguyên",        trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Bắc Kạn + Thái Nguyên" },
                new() { TenTinh = "Tỉnh Phú Thọ",            trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Vĩnh Phúc + Phú Thọ" },
                new() { TenTinh = "Tỉnh Bắc Ninh",           trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Bắc Giang + Bắc Ninh" },
                new() { TenTinh = "Tỉnh Hưng Yên",           trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Thái Bình + Hưng Yên" },
                new() { TenTinh = "Tỉnh Ninh Bình",          trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Hòa Bình + Ninh Bình" },

                // Miền Trung
                new() { TenTinh = "Tỉnh Thanh Hóa",          trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Không thay đổi" },
                new() { TenTinh = "Tỉnh Nghệ An",             trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Không thay đổi" },
                new() { TenTinh = "Tỉnh Hà Tĩnh",             trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Không thay đổi" },
                new() { TenTinh = "Tỉnh Quảng Trị",           trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Quảng Bình + Quảng Trị" },
                new() { TenTinh = "Tỉnh Quảng Ngãi",          trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Quảng Nam + Quảng Ngãi" },

                // Tây Nguyên
                new() { TenTinh = "Tỉnh Gia Lai",             trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Kon Tum + Gia Lai" },
                new() { TenTinh = "Tỉnh Đắk Lắk",            trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Đắk Lắk + Đắk Nông" },
                new() { TenTinh = "Tỉnh Lâm Đồng",            trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Đắk Nông + Lâm Đồng" },
                new() { TenTinh = "Tỉnh Khánh Hòa",           trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Phú Yên + Khánh Hòa" },

                // Miền Đông Nam Bộ
                new() { TenTinh = "Tỉnh Đồng Nai",            trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Bình Dương + Đồng Nai" },
                new() { TenTinh = "Tỉnh Tây Ninh",            trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Bình Phước + Tây Ninh" },

                // Miền Tây
                new() { TenTinh = "Tỉnh Vĩnh Long",           trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Bến Tre + Vĩnh Long" },
                new() { TenTinh = "Tỉnh Đồng Tháp",           trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Tiền Giang + Đồng Tháp" },
                new() { TenTinh = "Tỉnh An Giang",             trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Kiên Giang + An Giang" },
                new() { TenTinh = "Tỉnh Cà Mau",               trang_thai = "active", ngay_tao = DateTime.Now, GhiChu = "Sáp nhập: Bạc Liêu + Cà Mau" },
            };

            // Chỉ thêm những tỉnh chưa tồn tại trong DB
            var toAdd = allTinhs
                .Where(t => !existingNames.Contains(t.TenTinh!.ToLower()))
                .ToList();

            if (toAdd.Any())
            {
                context.DmTinhs.AddRange(toAdd);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedLoaiTuLieuAsync(ApplicationDbContext context)
        {
            // Chỉ seed nếu chưa có dữ liệu nào
            if (context.DmLoaiTuLieus.Any()) return;

            var loais = new List<DmLoaiTuLieu>
            {
                new() { TenLoaiTuLieu = "Đối tượng",  trang_thai = "active", ngay_tao = DateTime.Now },
                new() { TenLoaiTuLieu = "Quyết định", trang_thai = "active", ngay_tao = DateTime.Now },
                new() { TenLoaiTuLieu = "Hiện trường", trang_thai = "active", ngay_tao = DateTime.Now },
            };

            context.DmLoaiTuLieus.AddRange(loais);
            await context.SaveChangesAsync();
        }

        private static async Task SeedDonViAsync(ApplicationDbContext context)
        {
            // Chỉ seed nếu chưa có đơn vị gốc (Công an tỉnh)
            if (context.DmDonVis.Any(d => d.KyHieuDonVi == "CATDT")) return;

            // 1. Đơn vị gốc
            var root = new DmDonVi
            {
                TenDonVi = "Công an tỉnh Đồng Tháp", DonViChaId = null,
                KyHieuDonVi = "CATDT", ThuTuHienThi = 1,
                TenHienThi = "CÔNG AN TỈNH ĐỒNG THÁP", TenDiaDiem = "Đồng Tháp",
                IsRoot = true, TrangThai = "active", NgayTao = DateTime.Now
            };
            context.DmDonVis.Add(root);
            await context.SaveChangesAsync();
            int rootId = root.DonViId;

            // 2. Phòng ban cấp tỉnh
            var capTinh = new List<DmDonVi>
            {
                new() { TenDonVi="Phòng Tham mưu",                                      DonViChaId=rootId, KyHieuDonVi="PV01", ThuTuHienThi=2,  TenHienThi="PHÒNG THAM MƯU",        TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Hồ sơ nghiệp vụ",                              DonViChaId=rootId, KyHieuDonVi="PV06", ThuTuHienThi=3,  TenHienThi="PHÒNG HS-NV",           TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Tổ chức cán bộ",                               DonViChaId=rootId, KyHieuDonVi="TCCB", ThuTuHienThi=4,  TenHienThi="PHÒNG TCCB",            TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Công tác chính trị",                           DonViChaId=rootId, KyHieuDonVi="PX03", ThuTuHienThi=5,  TenHienThi="PHÒNG CTCT",            TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Thanh tra Công an tỉnh",                             DonViChaId=rootId, KyHieuDonVi="PX05", ThuTuHienThi=6,  TenHienThi="THANH TRA CAT",         TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Cơ quan Ủy ban kiểm tra Đảng ủy Công an tỉnh",     DonViChaId=rootId, KyHieuDonVi="PV05", ThuTuHienThi=6,  TenHienThi="ĐU CAT",               TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Hậu cần",                                      DonViChaId=rootId, KyHieuDonVi="PH10", ThuTuHienThi=7,  TenHienThi="PHÒNG HẬU CẦN",        TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng An ninh đối ngoại",                            DonViChaId=rootId, KyHieuDonVi="PA01", ThuTuHienThi=8,  TenHienThi="PHÒNG AN",              TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng An ninh nội địa",                              DonViChaId=rootId, KyHieuDonVi="PA02", ThuTuHienThi=9,  TenHienThi="PA NỘI ĐỊA",           TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng An ninh chính trị nội bộ",                    DonViChaId=rootId, KyHieuDonVi="PA03", ThuTuHienThi=10, TenHienThi="PA CT NỘI BỘ",         TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng An ninh kinh tế",                              DonViChaId=rootId, KyHieuDonVi="PA04", ThuTuHienThi=11, TenHienThi="PA KINH TẾ",           TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng An ninh mạng và phòng chống tội phạm công nghệ cao", DonViChaId=rootId, KyHieuDonVi="PA05", ThuTuHienThi=12, TenHienThi="PA MẠNG", TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Kỹ thuật nghiệp vụ và Ngoại tuyến",          DonViChaId=rootId, KyHieuDonVi="PA06", ThuTuHienThi=13, TenHienThi="PA KTNV",              TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Quản lý xuất nhập cảnh",                      DonViChaId=rootId, KyHieuDonVi="PA08", ThuTuHienThi=15, TenHienThi="PA QLXNC",             TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng An ninh điều tra",                             DonViChaId=rootId, KyHieuDonVi="PA09", ThuTuHienThi=16, TenHienThi="PA ĐIỀU TRA",          TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Văn phòng Cơ quan CSĐT",                             DonViChaId=rootId, KyHieuDonVi="PC01", ThuTuHienThi=18, TenHienThi="VP CSĐT",              TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Cảnh sát hình sự",                             DonViChaId=rootId, KyHieuDonVi="PC02", ThuTuHienThi=19, TenHienThi="PC HÌNH SỰ",           TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Cảnh sát kinh tế",                             DonViChaId=rootId, KyHieuDonVi="PC03", ThuTuHienThi=20, TenHienThi="PC KINH TẾ",           TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Cảnh sát điều tra tội phạm về ma túy",       DonViChaId=rootId, KyHieuDonVi="PC04", ThuTuHienThi=21, TenHienThi="PC MA TÚY",            TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Trại tạm giam",                                      DonViChaId=rootId, KyHieuDonVi="PC05", ThuTuHienThi=22, TenHienThi="TRẠI TẠM GIAM",        TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Cảnh sát Quản lý hành chính về trật tự xã hội", DonViChaId=rootId, KyHieuDonVi="PC06", ThuTuHienThi=23, TenHienThi="PC QLHC-TTXH", TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Cảnh sát Phòng cháy chữa cháy & Cứu nạn cứu hộ", DonViChaId=rootId, KyHieuDonVi="PC07", ThuTuHienThi=24, TenHienThi="PC PCCC-CNCH", TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Cảnh sát giao thông",                          DonViChaId=rootId, KyHieuDonVi="PC08", ThuTuHienThi=25, TenHienThi="PC GIAO THÔNG",        TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Kỹ thuật hình sự",                             DonViChaId=rootId, KyHieuDonVi="PC09", ThuTuHienThi=26, TenHienThi="PC KTHS",              TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Cảnh sát thi hành án hình sự và hỗ trợ tư pháp", DonViChaId=rootId, KyHieuDonVi="PC10", ThuTuHienThi=27, TenHienThi="PC THA", TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phòng Cảnh sát cơ động",                             DonViChaId=rootId, KyHieuDonVi="PK02", ThuTuHienThi=28, TenHienThi="PC CƠ ĐỘNG",           TenDiaDiem="Đồng Tháp", IsRoot=true,  TrangThai="active", NgayTao=DateTime.Now },
            };
            context.DmDonVis.AddRange(capTinh);
            await context.SaveChangesAsync();

            // 3. Các đơn vị cấp xã/phường (IsRoot = false)
            var capXa = new List<DmDonVi>
            {
                new() { TenDonVi="Phường Mỹ Tho",         DonViChaId=rootId, KyHieuDonVi="PMT",    ThuTuHienThi=27,  TenHienThi="CA P.MỸ THO",          TenDiaDiem="Phường Mỹ Tho",         IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Đạo Thạnh",      DonViChaId=rootId, KyHieuDonVi="PDT",    ThuTuHienThi=28,  TenHienThi="CA P.ĐẠO THẠNH",       TenDiaDiem="Phường Đạo Thạnh",      IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Mỹ Phong",       DonViChaId=rootId, KyHieuDonVi="PMP",    ThuTuHienThi=29,  TenHienThi="CA P.MỸ PHONG",        TenDiaDiem="Phường Mỹ Phong",       IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Thới Sơn",       DonViChaId=rootId, KyHieuDonVi="PTS",    ThuTuHienThi=30,  TenHienThi="CA P.THỚI SƠN",        TenDiaDiem="Phường Thới Sơn",       IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Trung An",       DonViChaId=rootId, KyHieuDonVi="PTA",    ThuTuHienThi=31,  TenHienThi="CA P.TRUNG AN",        TenDiaDiem="Phường Trung An",       IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Gò Công",        DonViChaId=rootId, KyHieuDonVi="PGC",    ThuTuHienThi=32,  TenHienThi="CA P.GÒ CÔNG",         TenDiaDiem="Phường Gò Công",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Long Thuận",     DonViChaId=rootId, KyHieuDonVi="PLT",    ThuTuHienThi=33,  TenHienThi="CA P.LONG THUẬN",      TenDiaDiem="Phường Long Thuận",     IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Sơn Qui",        DonViChaId=rootId, KyHieuDonVi="PSQ",    ThuTuHienThi=34,  TenHienThi="CA P.SƠN QUI",         TenDiaDiem="Phường Sơn Qui",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Bình Xuân",      DonViChaId=rootId, KyHieuDonVi="PBX",    ThuTuHienThi=35,  TenHienThi="CA P.BÌNH XUÂN",       TenDiaDiem="Phường Bình Xuân",      IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Mỹ Phước Tây",  DonViChaId=rootId, KyHieuDonVi="PMPT",   ThuTuHienThi=36,  TenHienThi="CA P.MỸ PHƯỚC TÂY",   TenDiaDiem="Phường Mỹ Phước Tây",  IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Thanh Hoà",      DonViChaId=rootId, KyHieuDonVi="PTH",    ThuTuHienThi=37,  TenHienThi="CA P.THANH HOÀ",       TenDiaDiem="Phường Thanh Hoà",      IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Cai Lậy",        DonViChaId=rootId, KyHieuDonVi="PCL",    ThuTuHienThi=38,  TenHienThi="CA P.CAI LẬY",         TenDiaDiem="Phường Cai Lậy",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Nhị Quý",        DonViChaId=rootId, KyHieuDonVi="PNQ",    ThuTuHienThi=39,  TenHienThi="CA P.NHỊ QUÝ",         TenDiaDiem="Phường Nhị Quý",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Phú",            DonViChaId=rootId, KyHieuDonVi="XTP",    ThuTuHienThi=40,  TenHienThi="CA X.TÂN PHÚ",         TenDiaDiem="Xã Tân Phú",            IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Thanh Hưng",         DonViChaId=rootId, KyHieuDonVi="XTH",    ThuTuHienThi=41,  TenHienThi="CA X.THANH HƯNG",      TenDiaDiem="Xã Thanh Hưng",         IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã An Hữu",             DonViChaId=rootId, KyHieuDonVi="XAH",    ThuTuHienThi=42,  TenHienThi="CA X.AN HỮU",          TenDiaDiem="Xã An Hữu",             IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Mỹ Lợi",             DonViChaId=rootId, KyHieuDonVi="XML",    ThuTuHienThi=43,  TenHienThi="CA X.MỸ LỢI",          TenDiaDiem="Xã Mỹ Lợi",             IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Mỹ Đức Tây",        DonViChaId=rootId, KyHieuDonVi="XMDT",   ThuTuHienThi=44,  TenHienThi="CA X.MỸ ĐỨC TÂY",    TenDiaDiem="Xã Mỹ Đức Tây",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Mỹ Thiện",           DonViChaId=rootId, KyHieuDonVi="XMT",    ThuTuHienThi=45,  TenHienThi="CA X.MỸ THIỆN",        TenDiaDiem="Xã Mỹ Thiện",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Hậu Mỹ",             DonViChaId=rootId, KyHieuDonVi="XHM",    ThuTuHienThi=46,  TenHienThi="CA X.HẬU MỸ",          TenDiaDiem="Xã Hậu Mỹ",             IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Hội Cư",             DonViChaId=rootId, KyHieuDonVi="XHC",    ThuTuHienThi=47,  TenHienThi="CA X.HỘI CƯ",          TenDiaDiem="Xã Hội Cư",             IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Cái Bè",             DonViChaId=rootId, KyHieuDonVi="XCB",    ThuTuHienThi=48,  TenHienThi="CA X.CÁI BÈ",          TenDiaDiem="Xã Cái Bè",             IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Bình Phú",           DonViChaId=rootId, KyHieuDonVi="XBP",    ThuTuHienThi=49,  TenHienThi="CA X.BÌNH PHÚ",        TenDiaDiem="Xã Bình Phú",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Hiệp Đức",           DonViChaId=rootId, KyHieuDonVi="XHD",    ThuTuHienThi=50,  TenHienThi="CA X.HIỆP ĐỨC",        TenDiaDiem="Xã Hiệp Đức",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Ngũ Hiệp",           DonViChaId=rootId, KyHieuDonVi="XNH",    ThuTuHienThi=51,  TenHienThi="CA X.NGŨ HIỆP",        TenDiaDiem="Xã Ngũ Hiệp",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Long Tiên",          DonViChaId=rootId, KyHieuDonVi="XLT",    ThuTuHienThi=52,  TenHienThi="CA X.LONG TIÊN",       TenDiaDiem="Xã Long Tiên",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Mỹ Thành",           DonViChaId=rootId, KyHieuDonVi="XMT2",   ThuTuHienThi=53,  TenHienThi="CA X.MỸ THÀNH",        TenDiaDiem="Xã Mỹ Thành",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Thạnh Phú",          DonViChaId=rootId, KyHieuDonVi="XTP2",   ThuTuHienThi=54,  TenHienThi="CA X.THẠNH PHÚ",       TenDiaDiem="Xã Thạnh Phú",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Phước 1",        DonViChaId=rootId, KyHieuDonVi="XTP1",   ThuTuHienThi=55,  TenHienThi="CA X.TÂN PHƯỚC 1",    TenDiaDiem="Xã Tân Phước 1",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Phước 2",        DonViChaId=rootId, KyHieuDonVi="XTP22",  ThuTuHienThi=56,  TenHienThi="CA X.TÂN PHƯỚC 2",    TenDiaDiem="Xã Tân Phước 2",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Phước 3",        DonViChaId=rootId, KyHieuDonVi="XTP3",   ThuTuHienThi=57,  TenHienThi="CA X.TÂN PHƯỚC 3",    TenDiaDiem="Xã Tân Phước 3",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Hưng Thạnh",         DonViChaId=rootId, KyHieuDonVi="XHT",    ThuTuHienThi=58,  TenHienThi="CA X.HƯNG THẠNH",      TenDiaDiem="Xã Hưng Thạnh",         IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Hương",          DonViChaId=rootId, KyHieuDonVi="XTH2",   ThuTuHienThi=59,  TenHienThi="CA X.TÂN HƯƠNG",       TenDiaDiem="Xã Tân Hương",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Châu Thành",         DonViChaId=rootId, KyHieuDonVi="XCT",    ThuTuHienThi=60,  TenHienThi="CA X.CHÂU THÀNH",      TenDiaDiem="Xã Châu Thành",         IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Long Hưng",          DonViChaId=rootId, KyHieuDonVi="XLH",    ThuTuHienThi=61,  TenHienThi="CA X.LONG HƯNG",       TenDiaDiem="Xã Long Hưng",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Long Định",          DonViChaId=rootId, KyHieuDonVi="XLD",    ThuTuHienThi=62,  TenHienThi="CA X.LONG ĐỊNH",       TenDiaDiem="Xã Long Định",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Vĩnh Kim",           DonViChaId=rootId, KyHieuDonVi="XVK",    ThuTuHienThi=63,  TenHienThi="CA X.VĨNH KIM",        TenDiaDiem="Xã Vĩnh Kim",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Kim Sơn",            DonViChaId=rootId, KyHieuDonVi="XKS",    ThuTuHienThi=64,  TenHienThi="CA X.KIM SƠN",         TenDiaDiem="Xã Kim Sơn",            IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Bình Trưng",         DonViChaId=rootId, KyHieuDonVi="XBT",    ThuTuHienThi=65,  TenHienThi="CA X.BÌNH TRƯNG",      TenDiaDiem="Xã Bình Trưng",         IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Mỹ Tịnh An",        DonViChaId=rootId, KyHieuDonVi="XMTA",   ThuTuHienThi=66,  TenHienThi="CA X.MỸ TỊNH AN",     TenDiaDiem="Xã Mỹ Tịnh An",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Lương Hoà Lạc",     DonViChaId=rootId, KyHieuDonVi="XLHL",   ThuTuHienThi=67,  TenHienThi="CA X.LƯƠNG HOÀ LẠC",  TenDiaDiem="Xã Lương Hoà Lạc",     IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Thuận Bình",    DonViChaId=rootId, KyHieuDonVi="XTTB",   ThuTuHienThi=68,  TenHienThi="CA X.TÂN THUẬN BÌNH", TenDiaDiem="Xã Tân Thuận Bình",    IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Chợ Gạo",            DonViChaId=rootId, KyHieuDonVi="XCG",    ThuTuHienThi=69,  TenHienThi="CA X.CHỢ GẠO",         TenDiaDiem="Xã Chợ Gạo",            IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã An Thạnh Thủy",     DonViChaId=rootId, KyHieuDonVi="XATT",   ThuTuHienThi=70,  TenHienThi="CA X.AN THẠNH THỦY",  TenDiaDiem="Xã An Thạnh Thủy",     IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Bình Ninh",          DonViChaId=rootId, KyHieuDonVi="XBN",    ThuTuHienThi=71,  TenHienThi="CA X.BÌNH NINH",       TenDiaDiem="Xã Bình Ninh",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Vĩnh Bình",          DonViChaId=rootId, KyHieuDonVi="XVB",    ThuTuHienThi=72,  TenHienThi="CA X.VĨNH BÌNH",       TenDiaDiem="Xã Vĩnh Bình",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Đồng Sơn",           DonViChaId=rootId, KyHieuDonVi="XDS",    ThuTuHienThi=73,  TenHienThi="CA X.ĐỒNG SƠN",        TenDiaDiem="Xã Đồng Sơn",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Phú Thành",          DonViChaId=rootId, KyHieuDonVi="XPT",    ThuTuHienThi=74,  TenHienThi="CA X.PHÚ THÀNH",       TenDiaDiem="Xã Phú Thành",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Long Bình",          DonViChaId=rootId, KyHieuDonVi="XLB",    ThuTuHienThi=75,  TenHienThi="CA X.LONG BÌNH",       TenDiaDiem="Xã Long Bình",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Vĩnh Hựu",           DonViChaId=rootId, KyHieuDonVi="XVH",    ThuTuHienThi=76,  TenHienThi="CA X.VĨNH HỰU",        TenDiaDiem="Xã Vĩnh Hựu",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Gò Công Đông",       DonViChaId=rootId, KyHieuDonVi="XGCD",   ThuTuHienThi=77,  TenHienThi="CA X.GÒ CÔNG ĐÔNG",    TenDiaDiem="Xã Gò Công Đông",       IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Điền",           DonViChaId=rootId, KyHieuDonVi="XTD",    ThuTuHienThi=78,  TenHienThi="CA X.TÂN ĐIỀN",        TenDiaDiem="Xã Tân Điền",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Hoà",            DonViChaId=rootId, KyHieuDonVi="XTH3",   ThuTuHienThi=79,  TenHienThi="CA X.TÂN HOÀ",         TenDiaDiem="Xã Tân Hoà",            IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Đông",           DonViChaId=rootId, KyHieuDonVi="XTDD",   ThuTuHienThi=80,  TenHienThi="CA X.TÂN ĐÔNG",        TenDiaDiem="Xã Tân Đông",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Gia Thuận",          DonViChaId=rootId, KyHieuDonVi="XGT",    ThuTuHienThi=81,  TenHienThi="CA X.GIA THUẬN",       TenDiaDiem="Xã Gia Thuận",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Thới",           DonViChaId=rootId, KyHieuDonVi="XTT",    ThuTuHienThi=82,  TenHienThi="CA X.TÂN THỚI",        TenDiaDiem="Xã Tân Thới",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Phú Đông",       DonViChaId=rootId, KyHieuDonVi="XTPD",   ThuTuHienThi=83,  TenHienThi="CA X.TÂN PHÚ ĐÔNG",    TenDiaDiem="Xã Tân Phú Đông",       IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Hồng",           DonViChaId=rootId, KyHieuDonVi="XTH4",   ThuTuHienThi=84,  TenHienThi="CA X.TÂN HỒNG",        TenDiaDiem="Xã Tân Hồng",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Thành",          DonViChaId=rootId, KyHieuDonVi="XTT2",   ThuTuHienThi=85,  TenHienThi="CA X.TÂN THÀNH",       TenDiaDiem="Xã Tân Thành",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Hộ Cơ",         DonViChaId=rootId, KyHieuDonVi="XTHC",   ThuTuHienThi=86,  TenHienThi="CA X.TÂN HỘ CƠ",      TenDiaDiem="Xã Tân Hộ Cơ",         IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã An Phước",           DonViChaId=rootId, KyHieuDonVi="XAP",    ThuTuHienThi=87,  TenHienThi="CA X.AN PHƯỚC",        TenDiaDiem="Xã An Phước",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường An Bình",        DonViChaId=rootId, KyHieuDonVi="PAB",    ThuTuHienThi=88,  TenHienThi="CA P.AN BÌNH",         TenDiaDiem="Phường An Bình",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Hồng Ngự",      DonViChaId=rootId, KyHieuDonVi="PHN",    ThuTuHienThi=89,  TenHienThi="CA P.HỒNG NGỰ",        TenDiaDiem="Phường Hồng Ngự",      IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Thường Lạc",    DonViChaId=rootId, KyHieuDonVi="PTL",    ThuTuHienThi=90,  TenHienThi="CA P.THƯỜNG LẠC",      TenDiaDiem="Phường Thường Lạc",    IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Thường Phước",       DonViChaId=rootId, KyHieuDonVi="XTP5",   ThuTuHienThi=91,  TenHienThi="CA X.THƯỜNG PHƯỚC",    TenDiaDiem="Xã Thường Phước",       IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Long Khánh",         DonViChaId=rootId, KyHieuDonVi="XLK",    ThuTuHienThi=92,  TenHienThi="CA X.LONG KHÁNH",      TenDiaDiem="Xã Long Khánh",         IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Long Phú Thuận",    DonViChaId=rootId, KyHieuDonVi="XLPT",   ThuTuHienThi=93,  TenHienThi="CA X.LONG PHÚ THUẬN",  TenDiaDiem="Xã Long Phú Thuận",    IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã An Hoà",             DonViChaId=rootId, KyHieuDonVi="XAH2",   ThuTuHienThi=94,  TenHienThi="CA X.AN HOÀ",          TenDiaDiem="Xã An Hoà",             IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tam Nông",           DonViChaId=rootId, KyHieuDonVi="XTN",    ThuTuHienThi=95,  TenHienThi="CA X.TAM NÔNG",        TenDiaDiem="Xã Tam Nông",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Phú Thọ",            DonViChaId=rootId, KyHieuDonVi="XPT2",   ThuTuHienThi=96,  TenHienThi="CA X.PHÚ THỌ",         TenDiaDiem="Xã Phú Thọ",            IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tràm Chim",          DonViChaId=rootId, KyHieuDonVi="XTC",    ThuTuHienThi=97,  TenHienThi="CA X.TRÀM CHIM",       TenDiaDiem="Xã Tràm Chim",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Phú Cường",          DonViChaId=rootId, KyHieuDonVi="XPC",    ThuTuHienThi=98,  TenHienThi="CA X.PHÚ CƯỜNG",       TenDiaDiem="Xã Phú Cường",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã An Long",            DonViChaId=rootId, KyHieuDonVi="XAL",    ThuTuHienThi=99,  TenHienThi="CA X.AN LONG",         TenDiaDiem="Xã An Long",            IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Thanh Bình",         DonViChaId=rootId, KyHieuDonVi="XTB",    ThuTuHienThi=100, TenHienThi="CA X.THANH BÌNH",      TenDiaDiem="Xã Thanh Bình",         IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Thạnh",          DonViChaId=rootId, KyHieuDonVi="XTT3",   ThuTuHienThi=101, TenHienThi="CA X.TÂN THẠNH",       TenDiaDiem="Xã Tân Thạnh",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Bình Thành",         DonViChaId=rootId, KyHieuDonVi="XBT2",   ThuTuHienThi=102, TenHienThi="CA X.BÌNH THÀNH",      TenDiaDiem="Xã Bình Thành",         IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Long",           DonViChaId=rootId, KyHieuDonVi="XTL",    ThuTuHienThi=103, TenHienThi="CA X.TÂN LONG",        TenDiaDiem="Xã Tân Long",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tháp Mười",          DonViChaId=rootId, KyHieuDonVi="XTM",    ThuTuHienThi=104, TenHienThi="CA X.THÁP MƯỜI",       TenDiaDiem="Xã Tháp Mười",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Thanh Mỹ",           DonViChaId=rootId, KyHieuDonVi="XTMY",   ThuTuHienThi=105, TenHienThi="CA X.THANH MỸ",        TenDiaDiem="Xã Thanh Mỹ",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Mỹ Quí",             DonViChaId=rootId, KyHieuDonVi="XMQ",    ThuTuHienThi=106, TenHienThi="CA X.MỸ QUÍ",          TenDiaDiem="Xã Mỹ Quí",             IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Đốc Binh Kiều",     DonViChaId=rootId, KyHieuDonVi="XDBK",   ThuTuHienThi=107, TenHienThi="CA X.ĐỐC BINH KIỀU",  TenDiaDiem="Xã Đốc Binh Kiều",     IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Trường Xuân",        DonViChaId=rootId, KyHieuDonVi="XTX",    ThuTuHienThi=108, TenHienThi="CA X.TRƯỜNG XUÂN",     TenDiaDiem="Xã Trường Xuân",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Phương Thịnh",       DonViChaId=rootId, KyHieuDonVi="XPT3",   ThuTuHienThi=109, TenHienThi="CA X.PHƯƠNG THỊNH",    TenDiaDiem="Xã Phương Thịnh",       IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Phong Mỹ",           DonViChaId=rootId, KyHieuDonVi="XPM",    ThuTuHienThi=110, TenHienThi="CA X.PHONG MỸ",        TenDiaDiem="Xã Phong Mỹ",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Ba Sao",             DonViChaId=rootId, KyHieuDonVi="XBS",    ThuTuHienThi=111, TenHienThi="CA X.BA SAO",          TenDiaDiem="Xã Ba Sao",             IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Mỹ Thọ",             DonViChaId=rootId, KyHieuDonVi="XMT3",   ThuTuHienThi=112, TenHienThi="CA X.MỸ THỌ",          TenDiaDiem="Xã Mỹ Thọ",             IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Bình Hàng Trung",   DonViChaId=rootId, KyHieuDonVi="XBHT",   ThuTuHienThi=113, TenHienThi="CA X.BÌNH HÀNG TRUNG", TenDiaDiem="Xã Bình Hàng Trung",   IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Mỹ Hiệp",            DonViChaId=rootId, KyHieuDonVi="XMH",    ThuTuHienThi=114, TenHienThi="CA X.MỸ HIỆP",         TenDiaDiem="Xã Mỹ Hiệp",            IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Cao Lãnh",       DonViChaId=rootId, KyHieuDonVi="PCL2",   ThuTuHienThi=115, TenHienThi="CA P.CAO LÃNH",        TenDiaDiem="Phường Cao Lãnh",       IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Mỹ Ngãi",        DonViChaId=rootId, KyHieuDonVi="PMN",    ThuTuHienThi=116, TenHienThi="CA P.MỸ NGÃI",         TenDiaDiem="Phường Mỹ Ngãi",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Mỹ Trà",         DonViChaId=rootId, KyHieuDonVi="PMT2",   ThuTuHienThi=117, TenHienThi="CA P.MỸ TRÀ",          TenDiaDiem="Phường Mỹ Trà",         IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Mỹ An Hưng",        DonViChaId=rootId, KyHieuDonVi="XMAH",   ThuTuHienThi=118, TenHienThi="CA X.MỸ AN HƯNG",      TenDiaDiem="Xã Mỹ An Hưng",        IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Khánh Trung",   DonViChaId=rootId, KyHieuDonVi="XTKTR",  ThuTuHienThi=119, TenHienThi="CA X.TÂN KHÁNH TRUNG", TenDiaDiem="Xã Tân Khánh Trung",   IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Lấp Vò",             DonViChaId=rootId, KyHieuDonVi="XLV",    ThuTuHienThi=120, TenHienThi="CA X.LẤP VÒ",          TenDiaDiem="Xã Lấp Vò",             IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Lai Vung",           DonViChaId=rootId, KyHieuDonVi="XLVUNG", ThuTuHienThi=121, TenHienThi="CA X.LAI VUNG",        TenDiaDiem="Xã Lai Vung",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Hoà Long",           DonViChaId=rootId, KyHieuDonVi="XHL",    ThuTuHienThi=122, TenHienThi="CA X.HOÀ LONG",        TenDiaDiem="Xã Hoà Long",           IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Phong Hoà",          DonViChaId=rootId, KyHieuDonVi="XPH",    ThuTuHienThi=123, TenHienThi="CA X.PHONG HOÀ",       TenDiaDiem="Xã Phong Hoà",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Phường Sa Đéc",         DonViChaId=rootId, KyHieuDonVi="PSD",    ThuTuHienThi=124, TenHienThi="CA P.SA ĐÉC",          TenDiaDiem="Phường Sa Đéc",         IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Dương",          DonViChaId=rootId, KyHieuDonVi="XTDG",   ThuTuHienThi=125, TenHienThi="CA X.TÂN DƯƠNG",       TenDiaDiem="Xã Tân Dương",          IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Phú Hựu",            DonViChaId=rootId, KyHieuDonVi="XPHU",   ThuTuHienThi=126, TenHienThi="CA X.PHÚ HỰU",         TenDiaDiem="Xã Phú Hựu",            IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Nhuận Đông",    DonViChaId=rootId, KyHieuDonVi="XTND",   ThuTuHienThi=127, TenHienThi="CA X.TÂN NHUẬN ĐÔNG", TenDiaDiem="Xã Tân Nhuận Đông",    IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
                new() { TenDonVi="Xã Tân Phú Trung",     DonViChaId=rootId, KyHieuDonVi="XTPTR",  ThuTuHienThi=128, TenHienThi="CA X.TÂN PHÚ TRUNG",   TenDiaDiem="Xã Tân Phú Trung",     IsRoot=false, TrangThai="active", NgayTao=DateTime.Now },
            };
            context.DmDonVis.AddRange(capXa);
            await context.SaveChangesAsync();
        }
    }
}
