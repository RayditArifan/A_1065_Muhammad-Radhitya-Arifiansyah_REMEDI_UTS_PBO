
class Program
{
    static void Main()
    {
        var wm = new WarehouseManager();

        while (true)
        {
            Console.WriteLine("\n===== WAREHOUSE MENU =====");
            Console.WriteLine("1. Tambah Barang");
            Console.WriteLine("2. Ubah Nama Barang");
            Console.WriteLine("3. Lihat Info Barang (by Kode)");
            Console.WriteLine("4. Lihat Daftar Semua Barang");
            Console.WriteLine("5. Transaksi IN (Barang Masuk)");
            Console.WriteLine("6. Transaksi OUT (Barang Keluar)");
            Console.WriteLine("7. Lihat Riwayat Transaksi");
            Console.WriteLine("8. Ringkasan Stok");
            Console.WriteLine("0. Keluar");

            int pilih = ReadInt("Pilih: ");
            try
            {
                switch (pilih)
                {
                    case 1: TambahBarangMenu(wm); break;
                    case 2: UbahNamaMenu(wm); break;
                    case 3: LihatInfoBarangMenu(wm); break;
                    case 4: wm.PrintDaftarBarang(); break;
                    case 5: TransaksiInMenu(wm); break;
                    case 6: TransaksiOutMenu(wm); break;
                    case 7: wm.PrintRiwayatTransaksi(); break;
                    case 8: wm.PrintRingkasan(); break;
                    case 0:
                        Console.WriteLine("Sampai jumpa!");
                        return;
                    default:
                        Console.WriteLine("Pilihan tidak dikenal.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Gagal: " + ex.Message);
            }
        }
    }

    static void TambahBarangMenu(WarehouseManager wm)
    {
        Console.WriteLine("\n== Tambah Barang ==");
        int jenis = ReadInt("Jenis (1=Umum, 2=Mudah Pecah): ", 1, 2);
        Console.Write("Kode unik: ");
        string kode = (Console.ReadLine() ?? "").Trim();
        Console.Write("Nama barang: ");
        string nama = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(kode) || string.IsNullOrWhiteSpace(nama))
        {
            Console.WriteLine("Kode/Nama tidak boleh kosong.");
            return;
        }
        if (wm.Exists(kode))
        {
            Console.WriteLine("Kode sudah ada. Gagal menambahkan.");
            return;
        }

        // [PEWARISAN] Pembuatan objek turunan dari Barang
        Barang b = (jenis == 2) ? new BarangMudahPecah(kode, nama) : new BarangUmum(kode, nama);
        wm.TambahBarang(b);
        Console.WriteLine("Barang berhasil ditambahkan.");
    }

    static void UbahNamaMenu(WarehouseManager wm)
    {
        Console.WriteLine("\n== Ubah Nama Barang ==");
        Console.Write("Masukkan kode barang: ");
        string kode = (Console.ReadLine() ?? "").Trim();
        var b = wm.GetBarang(kode);
        if (b == null) { Console.WriteLine("Barang tidak ditemukan."); return; }
        Console.WriteLine("Nama saat ini: " + b.Nama);
        Console.Write("Nama baru: ");
        string namaBaru = (Console.ReadLine() ?? "").Trim();
        wm.UbahNamaBarang(kode, namaBaru); 
        Console.WriteLine("Nama barang diperbarui.");
    }

    static void LihatInfoBarangMenu(WarehouseManager wm)
    {
        Console.WriteLine("\n== Lihat Info Barang ==");
        Console.Write("Masukkan kode barang: ");
        string kode = (Console.ReadLine() ?? "").Trim();
        var b = wm.GetBarang(kode);
        if (b == null) { Console.WriteLine("Barang tidak ditemukan."); return; }
        Console.WriteLine(b.Detail());
    }

    static void TransaksiInMenu(WarehouseManager wm)
    {
        Console.WriteLine("\n== Transaksi IN ==");
        Console.Write("Kode barang: ");
        string kode = (Console.ReadLine() ?? "").Trim();
        int jumlah = ReadInt("Jumlah masuk: ", min: 1);
        wm.TransaksiIn(kode, jumlah); // [ENKAPSULASI] Perubahan stok terjadi via Barang.In()
        Console.WriteLine("Transaksi IN berhasil.");
    }

    static void TransaksiOutMenu(WarehouseManager wm)
    {
        Console.WriteLine("\n== Transaksi OUT ==");
        Console.Write("Kode barang: ");
        string kode = (Console.ReadLine() ?? "").Trim();
        int jumlah = ReadInt("Jumlah keluar: ", min: 1);
        wm.TransaksiOut(kode, jumlah);
        Console.WriteLine("Transaksi OUT berhasil.");
    }

    static int ReadInt(string prompt = null, int? min = null, int? max = null)
    {
        if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);
        while (true)
        {
            var s = Console.ReadLine();
            if (int.TryParse(s, out var val) &&
                (min == null || val >= min) &&
                (max == null || val <= max))
                return val;

            Console.Write("Masukkan angka yang valid"
                          + (min != null ? $" (>= {min})" : "")
                          + (max != null ? $" (<= {max})" : "")
                          + ": ");
        }
    }
}

// [ABSTRAKSI] Abstract class: mendefinisikan kontrak & perilaku umum untuk semua barang
abstract class Barang
{
    public string Kode { get; }
    public string Nama { get; private set; } 
    public int Stok { get; private set; }   

    protected Barang(string kode, string nama)
    {
        if (string.IsNullOrWhiteSpace(kode)) throw new ArgumentException("Kode wajib");
        if (string.IsNullOrWhiteSpace(nama)) throw new ArgumentException("Nama wajib");
        Kode = kode; Nama = nama; Stok = 0;
    }

    public void SetNama(string namaBaru)
    {
        if (string.IsNullOrWhiteSpace(namaBaru)) throw new ArgumentException("Nama tidak boleh kosong");
        Nama = namaBaru.Trim();
    }
    public void In(int jumlah)
    {
        if (jumlah <= 0) throw new ArgumentException("Jumlah masuk harus > 0");
        checked { Stok += jumlah; }
    }

    // [ENKAPSULASI] + [POLIMORFISME] Validasi stok & batas OUT per transaksi (melalui hook virtual)
    public void Out(int jumlah)
    {
        if (jumlah <= 0) throw new ArgumentException("Jumlah keluar harus > 0");
        if (jumlah > Stok) throw new ArgumentException("Jumlah keluar melebihi stok tersedia");
        int max = GetMaxOutPerTransaksi(); 
        if (jumlah > max)
            throw new ArgumentException(max == int.MaxValue
                ? "Jumlah keluar melebihi batas per transaksi."
                : $"Maksimal OUT/txn untuk tipe \"{Tipe}\" adalah {max}.");
        Stok -= jumlah;
    }
    public virtual int GetMaxOutPerTransaksi() => int.MaxValue;

    public string Detail()
    {
        string batas = GetMaxOutPerTransaksi() == int.MaxValue ? "-" : GetMaxOutPerTransaksi().ToString();
        return $"Kode: {Kode}\nNama: {Nama}\nTipe: {Tipe}\nStok: {Stok}\nBatas OUT/Transaksi: {batas}";
    }

    public abstract string Tipe { get; } // [ABSTRAKSI
}

class BarangUmum : Barang
{
    public BarangUmum(string kode, string nama) : base(kode, nama) { }
    public override string Tipe => "Umum"; // [ABSTRAKSI] Implementasi properti abstrak
}

class BarangMudahPecah : Barang
{
    public const int MAX_OUT = 10;
    public BarangMudahPecah(string kode, string nama) : base(kode, nama) { }

    // [POLIMORFISME]
    public override int GetMaxOutPerTransaksi() => MAX_OUT;

    public override string Tipe => "Mudah Pecah"; // [ABSTRAKSI] 
}

enum TipeTransaksi { IN, OUT }

class Transaksi
{
    public DateTime Waktu { get; }
    public TipeTransaksi Tipe { get; }
    public string KodeBarang { get; }
    public int Jumlah { get; }
    public int StokSetelah { get; }

    public Transaksi(TipeTransaksi tipe, string kodeBarang, int jumlah, int stokSetelah)
    {
        Waktu = DateTime.Now; Tipe = tipe; KodeBarang = kodeBarang; Jumlah = jumlah; StokSetelah = stokSetelah;
    }

    public string Pretty()
        => $"{Waktu:yyyy-MM-dd HH:mm:ss} | {Tipe} | Kode: {KodeBarang} | Jumlah: {Jumlah} | Stok Setelah: {StokSetelah}";
}

/* ====================== Manager ====================== */

class WarehouseManager
{
    private readonly Dictionary<string, Barang> _barangByKode =
        new Dictionary<string, Barang>(StringComparer.OrdinalIgnoreCase);
    private readonly List<Transaksi> _riwayat = new List<Transaksi>();

    public bool Exists(string kode) => _barangByKode.ContainsKey(kode);
    public void TambahBarang(Barang b) => _barangByKode[b.Kode] = b;

    public void UbahNamaBarang(string kode, string namaBaru)
    {
        var b = GetOrThrow(kode);
        b.SetNama(namaBaru); // [ENKAPSULASI] Perubahan Nama via method domain
    }

    public Barang? GetBarang(string kode)
        => _barangByKode.TryGetValue(kode, out var b) ? b : null;

    public void TransaksiIn(string kode, int jumlah)
    {
        var b = GetOrThrow(kode);
        b.In(jumlah); // [ENKAPSULASI] 
        _riwayat.Add(new Transaksi(TipeTransaksi.IN, b.Kode, jumlah, b.Stok));
    }

    public void TransaksiOut(string kode, int jumlah)
    {
        var b = GetOrThrow(kode);
        b.Out(jumlah); // [POLIMORFISME] 
        _riwayat.Add(new Transaksi(TipeTransaksi.OUT, b.Kode, jumlah, b.Stok));
    }

    private Barang GetOrThrow(string kode)
        => _barangByKode.TryGetValue(kode, out var b)
            ? b
            : throw new ArgumentException($"Barang dengan kode \"{kode}\" tidak ditemukan");

    public void PrintDaftarBarang()
    {
        if (_barangByKode.Count == 0) { Console.WriteLine("Belum ada barang."); return; }
        Console.WriteLine("\n== DAFTAR BARANG ==");
        Console.WriteLine($"{"Kode",-10} | {"Nama",-20} | {"Tipe",-12} | {"Stok",6}");
        Console.WriteLine(new string('-', 60));
        foreach (var b in _barangByKode.Values)
            Console.WriteLine($"{b.Kode,-10} | {b.Nama,-20} | {b.Tipe,-12} | {b.Stok,6}");
    }

    public void PrintRiwayatTransaksi()
    {
        if (_riwayat.Count == 0) { Console.WriteLine("Belum ada transaksi."); return; }
        Console.WriteLine("\n== RIWAYAT TRANSAKSI ==");
        foreach (var t in _riwayat) Console.WriteLine(t.Pretty());
    }

    public void PrintRingkasan()
    {
        int totalBarang = _barangByKode.Count;
        long totalStok = _barangByKode.Values.Sum(b => (long)b.Stok);
        long stokUmum = _barangByKode.Values.Where(b => b is BarangUmum).Sum(b => (long)b.Stok);
        long stokFragile = _barangByKode.Values.Where(b => b is BarangMudahPecah).Sum(b => (long)b.Stok);

        Console.WriteLine("\n== RINGKASAN STOK ==");
        Console.WriteLine("Jumlah jenis barang : " + totalBarang);
        Console.WriteLine("Total stok          : " + totalStok);
        Console.WriteLine("- Stok Barang Umum        : " + stokUmum);
        Console.WriteLine("- Stok Barang Mudah Pecah : " + stokFragile);
    }
}
