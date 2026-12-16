// Kelas: SI-26-09
// Kelompok: 05
// Anggota Kelompok:
// 1. Aldy Darmawan Putra (110012600043)
// 2. Arfika Rahma Carolina (110012600018)
// 3. Azza Wiyan Raissya Olaora (110012600255)
// 4. Bayu Ismi Pratama (110012600124)
// 5. Farrel Ardhiansyah Putra (11001260078)
#nullable disable
using System;

// Class untuk data layanan
class Layanan
{
  public string kode_0905;
  public string nama_0905;
  public double tarif_0905;
  public string deskripsi_0905;
}

// Class untuk data member
class Member
{
  public string kode_0905;
  public string nama_0905;
  public string telepon_0905;
}

// Class untuk data promo
class Promo
{
  public string kode_0905;
  public double diskon_0905;
}

// Class untuk metode pembayaran
class Pembayaran
{
  public string kode_0905;
  public string nama_0905;
  public string langkah_0905;
}

// Class untuk data transaksi
class Transaksi
{
  public string kode_0905;
  public string nama_0905;
  public string layanan_0905;
  public string pembayaran_0905;
  public double jarak_0905;
  public double hargaAwal_0905;
  public double diskon_0905;
  public double total_0905;
}

class Program
{
  // Array untuk menyimpan data, masing-masing maksimal 100
  static Layanan[] daftarLayanan_0905 = new Layanan[100];
  static Member[] daftarMember_0905 = new Member[100];
  static Promo[] daftarPromo_0905 = new Promo[100];
  static Pembayaran[] daftarPembayaran_0905 = new Pembayaran[100];
  static Transaksi[] daftarTransaksi_0905 = new Transaksi[100];

  // Jumlah data yang sudah terisi di tiap array
  static int jumlahLayanan_0905 = 0;
  static int jumlahMember_0905 = 0;
  static int jumlahPromo_0905 = 0;
  static int jumlahPembayaran_0905 = 0;
  static int jumlahTransaksi_0905 = 0;

  // Nomor urut untuk ID transaksi
  static int nomorTransaksi_0905 = 1;

  // Program dimulai dari sini
  static void Main()
  {
    isiDataAwal();
    login();

    // Menu diulang terus sampai pilih 0
    while (true)
    {
      try
      {
        Console.WriteLine("\n=== MENU UTAMA ADMIN ===");
        Console.WriteLine("1. Kelola Transaksi");
        Console.WriteLine("2. Kelola Layanan");
        Console.WriteLine("3. Kelola Member");
        Console.WriteLine("4. Kelola Promo");
        Console.WriteLine("5. Riwayat Transaksi");
        Console.WriteLine("6. Laporan");
        Console.WriteLine("7. Kelola Pembayaran");
        Console.WriteLine("8. Logout");
        Console.WriteLine("0. Keluar");

        switch (inputTeks("Pilih menu"))
        {
          case "1":
            kelolaTransaksi();
            break;
          case "2":
            kelolaLayanan();
            break;
          case "3":
            kelolaMember();
            break;
          case "4":
            kelolaPromo();
            break;
          case "5":
            riwayatTransaksi();
            break;
          case "6":
            laporan();
            break;
          case "7":
            kelolaPembayaran();
            break;
          case "8":
            if (konfirmasi("Yakin logout"))
            {
              login();
            }
            break;
          case "0":
            return;
          default:
            Console.WriteLine("Menu tidak tersedia.");
            break;
        }
      }
      catch (Exception)
      {
        Console.WriteLine("Terjadi kesalahan, silakan coba lagi.");
      }
    }
  }

  // Mengisi data contoh saat program pertama jalan
  static void isiDataAwal()
  {
    tambahLayanan("L1", "Reguler", 2000, "Layanan biasa");
    tambahLayanan("L2", "Premium", 3000, "Layanan prioritas");
    tambahMember("M01", "Budi", "08123456789");
    tambahPromo("HEMAT10", 10);
    tambahPembayaran("P1", "Tunai", "Siapkan uang;Serahkan ke admin;Terima kembalian dan struk");
    tambahPembayaran("P2", "Transfer Bank A", "Transfer ke rekening 1111111111;Tunjukkan bukti ke admin");
    tambahPembayaran("P3", "Transfer Bank B", "Transfer ke rekening 2222222222;Tunjukkan bukti ke admin");
    tambahPembayaran("P4", "Transfer Bank C", "Transfer ke rekening 3333333333;Tunjukkan bukti ke admin");
  }

  // ===== FUNGSI TAMBAH DATA =====
  // Membuat object baru, mengisinya, lalu menyimpan ke array
  static void tambahLayanan(string kode_0905, string nama_0905, double tarif_0905, string deskripsi_0905)
  {
    Layanan l_0905 = new Layanan();
    l_0905.kode_0905 = kode_0905;
    l_0905.nama_0905 = nama_0905;
    l_0905.tarif_0905 = tarif_0905;
    l_0905.deskripsi_0905 = deskripsi_0905;
    daftarLayanan_0905[jumlahLayanan_0905] = l_0905;
    jumlahLayanan_0905++;
  }

  static void tambahMember(string kode_0905, string nama_0905, string telepon_0905)
  {
    Member m_0905 = new Member();
    m_0905.kode_0905 = kode_0905;
    m_0905.nama_0905 = nama_0905;
    m_0905.telepon_0905 = telepon_0905;
    daftarMember_0905[jumlahMember_0905] = m_0905;
    jumlahMember_0905++;
  }

  static void tambahPromo(string kode_0905, double diskon_0905)
  {
    Promo p_0905 = new Promo();
    p_0905.kode_0905 = kode_0905;
    p_0905.diskon_0905 = diskon_0905;
    daftarPromo_0905[jumlahPromo_0905] = p_0905;
    jumlahPromo_0905++;
  }

  static void tambahPembayaran(string kode_0905, string nama_0905, string langkah_0905)
  {
    Pembayaran p_0905 = new Pembayaran();
    p_0905.kode_0905 = kode_0905;
    p_0905.nama_0905 = nama_0905;
    p_0905.langkah_0905 = langkah_0905;
    daftarPembayaran_0905[jumlahPembayaran_0905] = p_0905;
    jumlahPembayaran_0905++;
  }

  // ===== FUNGSI INPUT =====
  // Login diulang sampai username dan password benar
  static void login()
  {
    while (true)
    {
      Console.WriteLine("\n=== LOGIN ADMIN ===");
      string username_0905 = inputTeks("Username");
      string password_0905 = inputTeks("Password");
      if (username_0905 == "admin" && password_0905 == "123")
      {
        return;
      }
      Console.WriteLine("Login gagal.");
    }
  }

  // Input teks, tidak boleh kosong
  static string inputTeks(string label_0905)
  {
    while (true)
    {
      Console.Write(label_0905 + ": ");
      string teks_0905 = Console.ReadLine();
      if (teks_0905 != null && teks_0905.Trim() != "")
      {
        return teks_0905.Trim();
      }
      Console.WriteLine("Input tidak boleh kosong.");
    }
  }

  // Input angka, harus di antara min dan max
  static double inputAngka(string label_0905, double min_0905, double max_0905)
  {
    while (true)
    {
      try
      {
        double angka_0905 = double.Parse(inputTeks(label_0905));
        if (angka_0905 >= min_0905 && angka_0905 <= max_0905)
        {
          return angka_0905;
        }
        Console.WriteLine("Error: angka di luar batas.");
      }
      catch (Exception)
      {
        Console.WriteLine("Error: masukkan angka yang benar.");
      }
    }
  }

  // Bernilai true kalau dijawab y
  static bool konfirmasi(string label_0905)
  {
    return inputTeks(label_0905 + " (y/n)").ToLower() == "y";
  }

  // Menu aksi yang dipakai di menu kelola
  static string menuAksi()
  {
    Console.WriteLine("1. Tambah  2. Ubah  3. Hapus  4. Cari");
    return inputTeks("Aksi");
  }

  // ===== FUNGSI CARI =====
  // Mengembalikan indeks data, atau -1 kalau tidak ditemukan
  static int cariLayanan(string kunci_0905)
  {
    string k_0905 = kunci_0905.ToLower();
    for (int i = 0; i < jumlahLayanan_0905; i++)
    {
      if (daftarLayanan_0905[i].kode_0905.ToLower() == k_0905 || daftarLayanan_0905[i].nama_0905.ToLower() == k_0905)
      {
        return i;
      }
    }
    return -1;
  }

  static int cariMember(string kunci_0905)
  {
    string k_0905 = kunci_0905.ToLower();
    for (int i = 0; i < jumlahMember_0905; i++)
    {
      if (daftarMember_0905[i].kode_0905.ToLower() == k_0905 || daftarMember_0905[i].nama_0905.ToLower() == k_0905)
      {
        return i;
      }
    }
    return -1;
  }

  static int cariPromo(string kunci_0905)
  {
    for (int i = 0; i < jumlahPromo_0905; i++)
    {
      if (daftarPromo_0905[i].kode_0905.ToLower() == kunci_0905.ToLower())
      {
        return i;
      }
    }
    return -1;
  }

  static int cariPembayaran(string kunci_0905)
  {
    string k_0905 = kunci_0905.ToLower();
    for (int i = 0; i < jumlahPembayaran_0905; i++)
    {
      if (daftarPembayaran_0905[i].kode_0905.ToLower() == k_0905 || daftarPembayaran_0905[i].nama_0905.ToLower() == k_0905)
      {
        return i;
      }
    }
    return -1;
  }

  static int cariTransaksi(string kunci_0905)
  {
    for (int i = 0; i < jumlahTransaksi_0905; i++)
    {
      if (daftarTransaksi_0905[i].kode_0905.ToLower() == kunci_0905.ToLower())
      {
        return i;
      }
    }
    return -1;
  }

  // ===== TRANSAKSI =====
  static void kelolaTransaksi()
  {
    // Cek dulu apakah transaksi bisa dibuat
    if (jumlahLayanan_0905 == 0 || jumlahPembayaran_0905 == 0 || jumlahTransaksi_0905 == 100)
    {
      Console.WriteLine("Layanan/pembayaran kosong atau data transaksi penuh.");
      return;
    }

    // Kalau pelanggan adalah member, pakai nama membernya
    string pelanggan_0905 = inputTeks("Nama pelanggan / ID member");
    int member_0905 = cariMember(pelanggan_0905);
    if (member_0905 >= 0)
    {
      pelanggan_0905 = daftarMember_0905[member_0905].nama_0905;
    }

    // Pilih layanan, diulang sampai ketemu
    tampilLayanan();
    int pilihan_0905 = -1;
    while (pilihan_0905 == -1)
    {
      pilihan_0905 = cariLayanan(inputTeks("Pilih layanan (kode/nama)"));
    }
    Layanan layanan_0905 = daftarLayanan_0905[pilihan_0905];

    // Hitung harga awal
    double jarak_0905 = inputAngka("Jarak perjalanan (km)", 0, 100000);
    double hargaAwal_0905 = layanan_0905.tarif_0905 * jarak_0905;

    // Diskon jarak 10% kalau lebih dari 10 km
    double diskonJarak_0905 = 0;
    if (jarak_0905 > 10)
    {
      diskonJarak_0905 = hargaAwal_0905 * 0.10;
    }

    // Diskon promo kalau kodenya ada
    double diskonPromo_0905 = 0;
    int promo_0905 = cariPromo(inputTeks("Kode promo (- jika tidak ada)"));
    if (promo_0905 >= 0)
    {
      diskonPromo_0905 = hargaAwal_0905 * daftarPromo_0905[promo_0905].diskon_0905 / 100;
    }
    else
    {
      Console.WriteLine("Tidak ada promo yang dipakai.");
    }

    // Diskon member 5%
    double diskonMember_0905 = 0;
    if (member_0905 >= 0)
    {
      diskonMember_0905 = hargaAwal_0905 * 0.05;
    }

    // Total diskon tidak boleh melebihi harga awal
    double totalDiskon_0905 = diskonJarak_0905 + diskonPromo_0905 + diskonMember_0905;
    if (totalDiskon_0905 > hargaAwal_0905)
    {
      totalDiskon_0905 = hargaAwal_0905;
    }
    double total_0905 = hargaAwal_0905 - totalDiskon_0905;

    // Tampilkan rincian, N0 = pakai pemisah ribuan tanpa desimal
    Console.WriteLine("\n--- RINCIAN TAGIHAN ---");
    Console.WriteLine("Pelanggan    : " + pelanggan_0905);
    Console.WriteLine("Layanan      : " + layanan_0905.nama_0905);
    Console.WriteLine("Harga awal   : Rp" + hargaAwal_0905.ToString("N0"));
    Console.WriteLine("Diskon jarak : Rp" + diskonJarak_0905.ToString("N0"));
    Console.WriteLine("Diskon promo : Rp" + diskonPromo_0905.ToString("N0"));
    Console.WriteLine("Diskon member: Rp" + diskonMember_0905.ToString("N0"));
    Console.WriteLine("TOTAL BAYAR  : Rp" + total_0905.ToString("N0"));

    // Pilih metode pembayaran
    tampilPembayaran();
    int metode_0905 = -1;
    while (metode_0905 == -1)
    {
      metode_0905 = cariPembayaran(inputTeks("Pilih pembayaran (kode/nama)"));
    }
    Pembayaran bayar_0905 = daftarPembayaran_0905[metode_0905];
    tampilLangkah(bayar_0905);

    // Tunggu pembayaran diterima, atau batalkan
    while (!konfirmasi("Pembayaran sudah diterima"))
    {
      if (konfirmasi("Batalkan transaksi"))
      {
        Console.WriteLine("Transaksi dibatalkan.");
        return;
      }
    }

    // Simpan transaksi
    Transaksi t_0905 = new Transaksi();
    t_0905.kode_0905 = "T" + nomorTransaksi_0905;
    t_0905.nama_0905 = pelanggan_0905;
    t_0905.layanan_0905 = layanan_0905.nama_0905;
    t_0905.pembayaran_0905 = bayar_0905.nama_0905;
    t_0905.jarak_0905 = jarak_0905;
    t_0905.hargaAwal_0905 = hargaAwal_0905;
    t_0905.diskon_0905 = totalDiskon_0905;
    t_0905.total_0905 = total_0905;
    daftarTransaksi_0905[jumlahTransaksi_0905] = t_0905;
    jumlahTransaksi_0905++;
    nomorTransaksi_0905++;
    Console.WriteLine("Transaksi berhasil disimpan.");
  }

  // ===== LAYANAN =====
  static void tampilLayanan()
  {
    Console.WriteLine("\n--- DAFTAR LAYANAN ---");
    for (int i = 0; i < jumlahLayanan_0905; i++)
    {
      cetakLayanan(daftarLayanan_0905[i]);
    }
  }

  static void cetakLayanan(Layanan l_0905)
  {
    Console.WriteLine(l_0905.kode_0905 + " | " + l_0905.nama_0905 + " | Rp" + l_0905.tarif_0905.ToString("N0") + "/km | " + l_0905.deskripsi_0905);
  }

  static void kelolaLayanan()
  {
    tampilLayanan();
    string aksi_0905 = menuAksi();

    // Tambah data
    if (aksi_0905 == "1")
    {
      if (jumlahLayanan_0905 == 100)
      {
        Console.WriteLine("Data penuh.");
        return;
      }
      string nama_0905 = inputTeks("Nama layanan");
      if (cariLayanan(nama_0905) >= 0)
      {
        Console.WriteLine("Sudah dipakai.");
        return;
      }
      // Cari nomor kode yang belum dipakai
      int nomor_0905 = 1;
      while (cariLayanan("L" + nomor_0905) >= 0)
      {
        nomor_0905++;
      }
      double tarif_0905 = inputAngka("Tarif per km (tanpa titik)", 1, 1000000);
      tambahLayanan("L" + nomor_0905, nama_0905, tarif_0905, inputTeks("Deskripsi"));
      Console.WriteLine("Layanan berhasil disimpan.");
      return;
    }

    // Ubah, hapus, atau cari data
    int indeks_0905 = cariLayanan(inputTeks("Kode/nama layanan"));
    if (indeks_0905 == -1)
    {
      Console.WriteLine("Data tidak ditemukan.");
      return;
    }
    if (aksi_0905 == "2")
    {
      daftarLayanan_0905[indeks_0905].tarif_0905 = inputAngka("Tarif baru (tanpa titik)", 1, 1000000);
      daftarLayanan_0905[indeks_0905].deskripsi_0905 = inputTeks("Deskripsi baru");
      Console.WriteLine("Perubahan disimpan.");
    }
    else if (aksi_0905 == "3")
    {
      if (konfirmasi("Yakin hapus"))
      {
        // Geser data setelahnya ke depan
        for (int i = indeks_0905; i < jumlahLayanan_0905 - 1; i++)
        {
          daftarLayanan_0905[i] = daftarLayanan_0905[i + 1];
        }
        jumlahLayanan_0905--;
        Console.WriteLine("Data berhasil dihapus.");
      }
    }
    else if (aksi_0905 == "4")
    {
      cetakLayanan(daftarLayanan_0905[indeks_0905]);
    }
    else
    {
      Console.WriteLine("Aksi tidak tersedia.");
    }
  }

  // ===== MEMBER =====
  static void cetakMember(Member m_0905)
  {
    Console.WriteLine(m_0905.kode_0905 + " | " + m_0905.nama_0905 + " | " + m_0905.telepon_0905);
  }

  static void kelolaMember()
  {
    Console.WriteLine("\n--- DAFTAR MEMBER ---");
    for (int i = 0; i < jumlahMember_0905; i++)
    {
      cetakMember(daftarMember_0905[i]);
    }
    string aksi_0905 = menuAksi();

    // Tambah data
    if (aksi_0905 == "1")
    {
      if (jumlahMember_0905 == 100)
      {
        Console.WriteLine("Data penuh.");
        return;
      }
      string nama_0905 = inputTeks("Nama pelanggan");
      string kode_0905 = inputTeks("ID member");
      if (cariMember(kode_0905) >= 0)
      {
        Console.WriteLine("Sudah dipakai.");
        return;
      }
      tambahMember(kode_0905, nama_0905, inputTeks("Nomor telepon"));
      Console.WriteLine("Member berhasil disimpan.");
      return;
    }

    // Ubah, hapus, atau cari data
    int indeks_0905 = cariMember(inputTeks("ID/nama member"));
    if (indeks_0905 == -1)
    {
      Console.WriteLine("Data tidak ditemukan.");
      return;
    }
    if (aksi_0905 == "2")
    {
      daftarMember_0905[indeks_0905].nama_0905 = inputTeks("Nama baru");
      daftarMember_0905[indeks_0905].telepon_0905 = inputTeks("Telepon baru");
      Console.WriteLine("Perubahan disimpan.");
    }
    else if (aksi_0905 == "3")
    {
      if (konfirmasi("Yakin hapus"))
      {
        for (int i = indeks_0905; i < jumlahMember_0905 - 1; i++)
        {
          daftarMember_0905[i] = daftarMember_0905[i + 1];
        }
        jumlahMember_0905--;
        Console.WriteLine("Data berhasil dihapus.");
      }
    }
    else if (aksi_0905 == "4")
    {
      cetakMember(daftarMember_0905[indeks_0905]);
    }
    else
    {
      Console.WriteLine("Aksi tidak tersedia.");
    }
  }

  // ===== PROMO =====
  static void cetakPromo(Promo p_0905)
  {
    Console.WriteLine(p_0905.kode_0905 + " | " + p_0905.diskon_0905 + "%");
  }

  static void kelolaPromo()
  {
    Console.WriteLine("\n--- DAFTAR PROMO ---");
    for (int i = 0; i < jumlahPromo_0905; i++)
    {
      cetakPromo(daftarPromo_0905[i]);
    }
    string aksi_0905 = menuAksi();

    // Tambah data
    if (aksi_0905 == "1")
    {
      if (jumlahPromo_0905 == 100)
      {
        Console.WriteLine("Data penuh.");
        return;
      }
      string kode_0905 = inputTeks("Kode promo");
      if (cariPromo(kode_0905) >= 0)
      {
        Console.WriteLine("Sudah dipakai.");
        return;
      }
      tambahPromo(kode_0905, inputAngka("Diskon (%)", 1, 100));
      Console.WriteLine("Promo berhasil disimpan.");
      return;
    }

    // Ubah, hapus, atau cari data
    int indeks_0905 = cariPromo(inputTeks("Kode promo"));
    if (indeks_0905 == -1)
    {
      Console.WriteLine("Data tidak ditemukan.");
      return;
    }
    if (aksi_0905 == "2")
    {
      daftarPromo_0905[indeks_0905].diskon_0905 = inputAngka("Diskon baru (%)", 1, 100);
      Console.WriteLine("Perubahan disimpan.");
    }
    else if (aksi_0905 == "3")
    {
      if (konfirmasi("Yakin hapus"))
      {
        for (int i = indeks_0905; i < jumlahPromo_0905 - 1; i++)
        {
          daftarPromo_0905[i] = daftarPromo_0905[i + 1];
        }
        jumlahPromo_0905--;
        Console.WriteLine("Data berhasil dihapus.");
      }
    }
    else if (aksi_0905 == "4")
    {
      cetakPromo(daftarPromo_0905[indeks_0905]);
    }
    else
    {
      Console.WriteLine("Aksi tidak tersedia.");
    }
  }

  // ===== PEMBAYARAN =====
  static void tampilPembayaran()
  {
    Console.WriteLine("\n--- METODE PEMBAYARAN ---");
    for (int i = 0; i < jumlahPembayaran_0905; i++)
    {
      Console.WriteLine(daftarPembayaran_0905[i].kode_0905 + " | " + daftarPembayaran_0905[i].nama_0905);
    }
  }

  // Split memecah teks jadi array berdasarkan tanda ;
  static void tampilLangkah(Pembayaran p_0905)
  {
    Console.WriteLine("\n--- LANGKAH PEMBAYARAN " + p_0905.nama_0905 + " ---");
    string[] langkah_0905 = p_0905.langkah_0905.Split(';');
    for (int i = 0; i < langkah_0905.Length; i++)
    {
      Console.WriteLine((i + 1) + ". " + langkah_0905[i]);
    }
  }

  static void kelolaPembayaran()
  {
    tampilPembayaran();
    string aksi_0905 = menuAksi();

    // Tambah data
    if (aksi_0905 == "1")
    {
      if (jumlahPembayaran_0905 == 100)
      {
        Console.WriteLine("Data penuh.");
        return;
      }
      string nama_0905 = inputTeks("Nama metode");
      if (cariPembayaran(nama_0905) >= 0)
      {
        Console.WriteLine("Sudah dipakai.");
        return;
      }
      int nomor_0905 = 1;
      while (cariPembayaran("P" + nomor_0905) >= 0)
      {
        nomor_0905++;
      }
      tambahPembayaran("P" + nomor_0905, nama_0905, inputTeks("Langkah (pisahkan dengan ;)"));
      Console.WriteLine("Metode pembayaran berhasil disimpan.");
      return;
    }

    // Ubah, hapus, atau cari data
    int indeks_0905 = cariPembayaran(inputTeks("Kode/nama metode"));
    if (indeks_0905 == -1)
    {
      Console.WriteLine("Data tidak ditemukan.");
      return;
    }
    if (aksi_0905 == "2")
    {
      daftarPembayaran_0905[indeks_0905].langkah_0905 = inputTeks("Langkah baru (pisahkan dengan ;)");
      Console.WriteLine("Perubahan disimpan.");
    }
    else if (aksi_0905 == "3")
    {
      if (konfirmasi("Yakin hapus"))
      {
        for (int i = indeks_0905; i < jumlahPembayaran_0905 - 1; i++)
        {
          daftarPembayaran_0905[i] = daftarPembayaran_0905[i + 1];
        }
        jumlahPembayaran_0905--;
        Console.WriteLine("Data berhasil dihapus.");
      }
    }
    else if (aksi_0905 == "4")
    {
      tampilLangkah(daftarPembayaran_0905[indeks_0905]);
    }
    else
    {
      Console.WriteLine("Aksi tidak tersedia.");
    }
  }

  // ===== RIWAYAT DAN LAPORAN =====
  static void cetakTransaksi(Transaksi t_0905)
  {
    Console.WriteLine(t_0905.kode_0905 + " | " + t_0905.nama_0905 + " | " + t_0905.layanan_0905 + " | " + t_0905.jarak_0905 + " km | " + t_0905.pembayaran_0905);
    Console.WriteLine("  awal Rp" + t_0905.hargaAwal_0905.ToString("N0") + " | diskon Rp" + t_0905.diskon_0905.ToString("N0") + " | total Rp" + t_0905.total_0905.ToString("N0"));
  }

  // layanan "" berarti semua layanan
  static void tampilTransaksi(string layanan_0905, bool hanyaDiskon_0905)
  {
    int jumlahTampil_0905 = 0;
    for (int i = 0; i < jumlahTransaksi_0905; i++)
    {
      Transaksi t_0905 = daftarTransaksi_0905[i];
      // continue = lewati data yang tidak sesuai
      if (layanan_0905 != "" && t_0905.layanan_0905.ToLower() != layanan_0905.ToLower())
      {
        continue;
      }
      if (hanyaDiskon_0905 && t_0905.diskon_0905 <= 0)
      {
        continue;
      }
      cetakTransaksi(t_0905);
      jumlahTampil_0905++;
    }
    Console.WriteLine("Jumlah data: " + jumlahTampil_0905);
  }

  static void riwayatTransaksi()
  {
    Console.WriteLine("\n--- RIWAYAT TRANSAKSI ---");
    tampilTransaksi("", false);
    if (jumlahTransaksi_0905 == 0)
    {
      return;
    }
    Console.WriteLine("1. Detail  2. Cari  3. Ubah  4. Hapus");
    string aksi_0905 = inputTeks("Aksi");
    int indeks_0905 = cariTransaksi(inputTeks("ID transaksi"));
    if (indeks_0905 == -1)
    {
      Console.WriteLine("Data tidak ditemukan.");
      return;
    }
    if (aksi_0905 == "1" || aksi_0905 == "2")
    {
      cetakTransaksi(daftarTransaksi_0905[indeks_0905]);
    }
    else if (aksi_0905 == "3")
    {
      daftarTransaksi_0905[indeks_0905].nama_0905 = inputTeks("Nama pelanggan baru");
      Console.WriteLine("Perubahan disimpan.");
    }
    else if (aksi_0905 == "4")
    {
      if (konfirmasi("Yakin hapus"))
      {
        for (int i = indeks_0905; i < jumlahTransaksi_0905 - 1; i++)
        {
          daftarTransaksi_0905[i] = daftarTransaksi_0905[i + 1];
        }
        jumlahTransaksi_0905--;
        Console.WriteLine("Data berhasil dihapus.");
      }
    }
    else
    {
      Console.WriteLine("Aksi tidak tersedia.");
    }
  }

  // Menjumlahkan total semua transaksi
  static double hitungPendapatan()
  {
    double pendapatan_0905 = 0;
    for (int i = 0; i < jumlahTransaksi_0905; i++)
    {
      pendapatan_0905 += daftarTransaksi_0905[i].total_0905;
    }
    return pendapatan_0905;
  }

  static void laporan()
  {
    Console.WriteLine("\n1. Seluruh transaksi");
    Console.WriteLine("2. Pendapatan");
    Console.WriteLine("3. Berdasarkan layanan");
    Console.WriteLine("4. Pengguna diskon");
    switch (inputTeks("Pilih laporan"))
    {
      case "1":
        tampilTransaksi("", false);
        break;
      case "2":
        Console.WriteLine("Total pendapatan: Rp" + hitungPendapatan().ToString("N0"));
        break;
      case "3":
        tampilTransaksi(inputTeks("Nama layanan"), false);
        break;
      case "4":
        tampilTransaksi("", true);
        break;
      default:
        Console.WriteLine("Pilihan tidak tersedia.");
        break;
    }
    Console.Write("Tekan Enter untuk kembali...");
    Console.ReadLine();
  }
}