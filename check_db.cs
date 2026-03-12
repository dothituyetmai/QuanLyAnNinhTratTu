using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using QuanLyAnNinhTratTu.Data;
using QuanLyAnNinhTratTu.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((hostingContext, config) => {
        config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
    })
    .ConfigureServices((hostContext, services) => {
        var connectionString = hostContext.Configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));
    })
    .Build();

using var scope = host.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

var lastCase = db.VuViecTTXHs.OrderByDescending(v => v.Id).FirstOrDefault();
if (lastCase == null) {
    Console.WriteLine("No cases found.");
} else {
    Console.WriteLine($"Last Case ID: {lastCase.Id}, Title: {lastCase.TenVuViec}");
    
    var biHai = db.ThietHaiVeNguois.Where(x => x.VuViecId == lastCase.Id).Count();
    var taiSan = db.ThietHaiTaiSans.Where(x => x.VuViecTTXHId == lastCase.Id).Count();
    var thuHoi = db.ThuHois.Where(x => x.VuViecId == lastCase.Id).Count();
    var caNhan = db.DoiTuongTTXHs.Where(x => x.VuViecTTXHId == lastCase.Id).Count();

    Console.WriteLine($"Counts for ID {lastCase.Id}:");
    Console.WriteLine($"- Bi Hai: {biHai}");
    Console.WriteLine($"- Tai San: {taiSan}");
    Console.WriteLine($"- Thu Hoi: {thuHoi}");
    Console.WriteLine($"- Doi Tuong: {caNhan}");
}
