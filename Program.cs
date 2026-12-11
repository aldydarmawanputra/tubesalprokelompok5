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
using System.Globalization;

class Data
{
  public string kode_0905;
  public string nama_0905;
}

class Layanan : Data
{
  public double tarif_0905;
  public string deskripsi_0905;
}

class Member : Data
{
  public string telepon_0905;
}

class Promo : Data
{
  public double diskon_0905;
  public DateTime berlaku_0905;
}

class Pembayaran : Data
{
  public string langkah_0905;
}

class Transaksi : Data
{
  public string layanan_0905;
  public string pembayaran_0905;
  public double jarak_0905, hargaAwal_0905, diskon_0905, total_0905;
}

class Program
{
  static Layanan[] daftarLayanan_0905 = new Layanan[100];
  static Member[] daftarMember_0905 = new Member[100];
  static Promo[] daftarPromo_0905 = new Promo[100];
  static Transaksi[] daftarTransaksi_0905 = new Transaksi[100];
  static int jumlahLayanan_0905, jumlahMember_0905, jumlahPromo_0905, jumlahTransaksi_0905;
  static int nomorTransaksi_0905 = 1;
  static Pembayaran[] daftarPembayaran_0905 = new Pembayaran[100];
  static int jumlahPembayaran_0905;

  static void Main()
  {
    IsiDataAwal();
    Login();
    while (true)
    {
      Console.WriteLine("\n=== MENU UTAMA ADMIN ===");
      Console.WriteLine("1. Kelola Transaksi\n2. Kelola Layanan\n3. Kelola Member");
      Console.WriteLine("4. Kelola Promo\n5. Riwayat Transaksi\n6. Laporan\n7. Kelola Pembayaran\n8. Logout\n0. Keluar");
      switch (InputTeks("Pilih menu"))
      {
        case "1":
          KelolaTransaksi();
          break;
        case "2":
          KelolaLayanan();
          break;
        case "3":
          KelolaMember();
          break;
        case "4":
          KelolaPromo();
          break;
        case "5":
          RiwayatTransaksi();
          break;
        case "6":
          Laporan();
          break;
        case "7":
          KelolaPembayaran();
          break;
        case "8":
          if (Konfirmasi("Yakin logout"))
          {
            Console.WriteLine("Logout berhasil.");
            Login();
          }
          break;
        case "0":
          return;
        default:
          Console.WriteLine("Menu tidak tersedia.");
          break;
      }
    }
  }

  static void IsiDataAwal()
  {
    daftarLayanan_0905[jumlahLayanan_0905++] = new Layanan
    {
      kode_0905 = "L1",
      nama_0905 = "Reguler",
      tarif_0905 = 2000,
      deskripsi_0905 = "Layanan biasa"
    };
    daftarLayanan_0905[jumlahLayanan_0905++] = new Layanan
    {
      kode_0905 = "L2",
      nama_0905 = "Premium",
      tarif_0905 = 3000,
      deskripsi_0905 = "Layanan prioritas"
    };
    daftarMember_0905[jumlahMember_0905++] = new Member
    {
      kode_0905 = "M01",
      nama_0905 = "Budi",
      telepon_0905 = "08123456789"
    };
    daftarPromo_0905[jumlahPromo_0905++] = new Promo
    {
      kode_0905 = "HEMAT10",
      nama_0905 = "HEMAT10",
      diskon_0905 = 10,
      berlaku_0905 = new DateTime(2027, 12, 31)
    };
    daftarPembayaran_0905[jumlahPembayaran_0905++] = new Pembayaran
    {
      kode_0905 = "P1",
      nama_0905 = "Tunai",
      langkah_0905 = "Siapkan uang sesuai total;Serahkan uang ke admin;Terima kembalian dan struk"
    };
    daftarPembayaran_0905[jumlahPembayaran_0905++] = new Pembayaran
    {
      kode_0905 = "P2",
      nama_0905 = "Transfer Bank A",
      langkah_0905 = "Buka mobile banking atau ATM;Transfer ke rekening Bank A 1111111111;Masukkan nominal sesuai total;Tunjukkan bukti transfer ke admin"
    };
    daftarPembayaran_0905[jumlahPembayaran_0905++] = new Pembayaran
    {
      kode_0905 = "P3",
      nama_0905 = "Transfer Bank B",
      langkah_0905 = "Buka mobile banking atau ATM;Transfer ke rekening Bank B 2222222222;Masukkan nominal sesuai total;Tunjukkan bukti transfer ke admin"
    };
    daftarPembayaran_0905[jumlahPembayaran_0905++] = new Pembayaran
    {
      kode_0905 = "P4",
      nama_0905 = "Transfer Bank C",
      langkah_0905 = "Buka mobile banking atau ATM;Transfer ke rekening Bank C 3333333333;Masukkan nominal sesuai total;Tunjukkan bukti transfer ke admin"
    };
  }

  static void Login()
  {
    while (true)
    {
      Console.WriteLine("\n=== LOGIN ADMIN ===");
      string username_0905 = InputTeks("Username");
      string password_0905 = InputTeks("Password");
      if (username_0905 == "admin" && password_0905 == "123")
        return;
      Console.WriteLine("Login gagal.");
    }
  }

  static string InputTeks(string label_0905)
  {
    while (true)
    {
      Console.Write(label_0905 + ": ");
      string teks_0905 = Console.ReadLine();
      if (teks_0905 == null)
        Environment.Exit(0);
      if (teks_0905.Trim() != "")
        return teks_0905.Trim();
      Console.WriteLine("Input tidak boleh kosong.");
    }
  }

  static double InputAngka(string label_0905, double min_0905, double max_0905)
  {
    while (true)
    {
      try
      {
        double angka_0905 =
            double.Parse(InputTeks(label_0905).Replace(',', '.'), CultureInfo.InvariantCulture);
        if (angka_0905 >= min_0905 && angka_0905 <= max_0905)
          return angka_0905;
        Console.WriteLine("Error: angka di luar batas.");
      }
      catch (FormatException)
      {
        Console.WriteLine("Error: masukkan angka, bukan huruf.");
      }
    }
  }

  static DateTime InputTanggal(string label_0905)
  {
    while (true)
    {
      try
      {
        return DateTime.ParseExact(InputTeks(label_0905 + " (yyyy-MM-dd)"), "yyyy-MM-dd",
                                   CultureInfo.InvariantCulture);
      }
      catch (FormatException)
      {
        Console.WriteLine("Error: format tanggal salah.");
      }
    }
  }

  static int Cari(Data[] data_0905, int jumlah_0905, string kunci_0905)
  {
    for (int i_0905 = 0; i_0905 < jumlah_0905; i_0905++)
    {
      if (data_0905[i_0905].kode_0905.Equals(kunci_0905, StringComparison.OrdinalIgnoreCase) ||
          data_0905[i_0905].nama_0905.Equals(kunci_0905, StringComparison.OrdinalIgnoreCase))
        return i_0905;
    }
    return -1;
  }

  static int Pilih(Data[] data_0905, int jumlah_0905, string label_0905)
  {
    int indeks_0905 = Cari(data_0905, jumlah_0905, InputTeks(label_0905));
    if (indeks_0905 == -1)
      Console.WriteLine("Data tidak ditemukan.");
    return indeks_0905;
  }

  static bool Konfirmasi(string label_0905)
  {
    return InputTeks(label_0905 + " (y/n)").ToLower() == "y";
  }

  static void Hapus(Data[] data_0905, ref int jumlah_0905, int indeks_0905)
  {
    if (!Konfirmasi("Yakin hapus"))
      return;
    for (int i_0905 = indeks_0905; i_0905 < jumlah_0905 - 1; i_0905++)
      data_0905[i_0905] = data_0905[i_0905 + 1];
    data_0905[--jumlah_0905] = null;
    Console.WriteLine("Data berhasil dihapus.");
  }

  static void KelolaTransaksi()
  {
    if (jumlahLayanan_0905 == 0 || jumlahPembayaran_0905 == 0 ||
        jumlahTransaksi_0905 == daftarTransaksi_0905.Length)
    {
      Console.WriteLine("Layanan/metode pembayaran kosong atau data transaksi penuh.");
      return;
    }
    string pelanggan_0905 = InputTeks("Nama pelanggan / ID member");
    int member_0905 = Cari(daftarMember_0905, jumlahMember_0905, pelanggan_0905);
    if (member_0905 >= 0)
      pelanggan_0905 = daftarMember_0905[member_0905].nama_0905;

    TampilLayanan();
    int pilihan_0905;
    do
    {
      pilihan_0905 = Pilih(daftarLayanan_0905, jumlahLayanan_0905, "Pilih layanan (kode/nama)");
    } while (pilihan_0905 == -1);
    Layanan layanan_0905 = daftarLayanan_0905[pilihan_0905];

    double jarak_0905 = InputAngka("Jarak perjalanan (km)", 0, 100000);
    double hargaAwal_0905 = layanan_0905.tarif_0905 * jarak_0905;
    double diskonJarak_0905 = jarak_0905 > 10 ? hargaAwal_0905 * 0.10 : 0;

    double diskonPromo_0905 = 0;
    int promo_0905 = Cari(daftarPromo_0905, jumlahPromo_0905, InputTeks("Kode promo (- jika tidak ada)"));
    if (promo_0905 >= 0 && daftarPromo_0905[promo_0905].berlaku_0905 >= DateTime.Today)
      diskonPromo_0905 = hargaAwal_0905 * daftarPromo_0905[promo_0905].diskon_0905 / 100;
    else
      Console.WriteLine("Tidak ada promo yang berlaku.");

    double diskonMember_0905 = member_0905 >= 0 ? hargaAwal_0905 * 0.05 : 0;
    double totalDiskon_0905 =
        Math.Min(hargaAwal_0905, diskonJarak_0905 + diskonPromo_0905 + diskonMember_0905);
    double total_0905 = hargaAwal_0905 - totalDiskon_0905;

    Console.WriteLine("\n--- RINCIAN TAGIHAN ---");
    Console.WriteLine($"Pelanggan    : {pelanggan_0905}\nLayanan      : {layanan_0905.nama_0905}");
    Console.WriteLine($"Harga awal   : Rp{hargaAwal_0905:N0}\nDiskon jarak : Rp{diskonJarak_0905:N0}");
    Console.WriteLine($"Diskon promo : Rp{diskonPromo_0905:N0}\nDiskon member: Rp{diskonMember_0905:N0}");
    Console.WriteLine($"Total diskon : Rp{totalDiskon_0905:N0}\nTOTAL BAYAR  : Rp{total_0905:N0}");

    TampilPembayaran();
    int metode_0905;
    do
    {
      metode_0905 = Pilih(daftarPembayaran_0905, jumlahPembayaran_0905, "Pilih pembayaran (kode/nama)");
    } while (metode_0905 == -1);
    Pembayaran bayar_0905 = daftarPembayaran_0905[metode_0905];
    TampilLangkah(bayar_0905);
    Console.WriteLine($"Nominal: Rp{total_0905:N0}");

    while (!Konfirmasi("Konfirmasi admin: pembayaran sudah diterima"))
    {
      if (Konfirmasi("Batalkan transaksi"))
      {
        Console.WriteLine("Transaksi dibatalkan.");
        return;
      }
    }

    daftarTransaksi_0905[jumlahTransaksi_0905++] = new Transaksi
    {
      kode_0905 = "T" + nomorTransaksi_0905++,
      nama_0905 = pelanggan_0905,
      layanan_0905 = layanan_0905.nama_0905,
      jarak_0905 = jarak_0905,
      hargaAwal_0905 = hargaAwal_0905,
      diskon_0905 = totalDiskon_0905,
      total_0905 = total_0905,
      pembayaran_0905 = bayar_0905.nama_0905
    };
    Console.WriteLine("Transaksi berhasil disimpan.");
  }

  static void TampilLayanan()
  {
    Console.WriteLine("\n--- DAFTAR LAYANAN ---");
    for (int i_0905 = 0; i_0905 < jumlahLayanan_0905; i_0905++)
    {
      Layanan l_0905 = daftarLayanan_0905[i_0905];
      Console.WriteLine(
          $"{l_0905.kode_0905} | {l_0905.nama_0905} | Rp{l_0905.tarif_0905:N0}/km | {l_0905.deskripsi_0905}");
    }
  }

  static string MenuAksi()
  {
    Console.WriteLine("1. Tambah  2. Ubah  3. Hapus  4. Cari");
    return InputTeks("Aksi");
  }

  static string KodeBaru(Data[] data_0905, int jumlah_0905, string label_0905)
  {
    while (true)
    {
      string kode_0905 = InputTeks(label_0905);
      if (Cari(data_0905, jumlah_0905, kode_0905) == -1)
        return kode_0905;
      Console.WriteLine("Sudah dipakai.");
    }
  }

  static void KelolaLayanan()
  {
    TampilLayanan();
    string aksi_0905 = MenuAksi();
    if (aksi_0905 == "1" && jumlahLayanan_0905 < daftarLayanan_0905.Length)
    {
      string nama_0905 = KodeBaru(daftarLayanan_0905, jumlahLayanan_0905, "Nama layanan");
      int nomor_0905 = 1;
      while (Cari(daftarLayanan_0905, jumlahLayanan_0905, "L" + nomor_0905) >= 0)
        nomor_0905++;
      daftarLayanan_0905[jumlahLayanan_0905++] = new Layanan
      {
        kode_0905 = "L" + nomor_0905,
        nama_0905 = nama_0905,
        tarif_0905 = InputAngka("Tarif per km", 1, 1000000),
        deskripsi_0905 = InputTeks("Deskripsi")
      };
      Console.WriteLine("Layanan berhasil disimpan.");
      return;
    }
    if (aksi_0905 != "2" && aksi_0905 != "3" && aksi_0905 != "4")
    {
      Console.WriteLine("Aksi tidak tersedia / data penuh.");
      return;
    }
    int i_0905 = Pilih(daftarLayanan_0905, jumlahLayanan_0905, "Kode/nama layanan");
    if (i_0905 == -1)
      return;
    Layanan l_0905 = daftarLayanan_0905[i_0905];
    if (aksi_0905 == "2")
    {
      l_0905.tarif_0905 = InputAngka("Tarif baru", 1, 1000000);
      l_0905.deskripsi_0905 = InputTeks("Deskripsi baru");
      Console.WriteLine("Perubahan disimpan.");
    }
    else if (aksi_0905 == "3")
      Hapus(daftarLayanan_0905, ref jumlahLayanan_0905, i_0905);
    else
      Console.WriteLine($"{l_0905.nama_0905} | Rp{l_0905.tarif_0905:N0}/km | {l_0905.deskripsi_0905}");
  }

  static void KelolaMember()
  {
    Console.WriteLine("\n--- DAFTAR MEMBER ---");
    for (int j_0905 = 0; j_0905 < jumlahMember_0905; j_0905++)
      Console.WriteLine(
          $"{daftarMember_0905[j_0905].kode_0905} | {daftarMember_0905[j_0905].nama_0905} | {daftarMember_0905[j_0905].telepon_0905}");
    string aksi_0905 = MenuAksi();
    if (aksi_0905 == "1" && jumlahMember_0905 < daftarMember_0905.Length)
    {
      daftarMember_0905[jumlahMember_0905] = new Member
      {
        nama_0905 = InputTeks("Nama pelanggan"),
        kode_0905 = KodeBaru(daftarMember_0905, jumlahMember_0905, "ID member"),
        telepon_0905 = InputTeks("Nomor telepon")
      };
      jumlahMember_0905++;
      Console.WriteLine("Member berhasil disimpan.");
      return;
    }
    if (aksi_0905 != "2" && aksi_0905 != "3" && aksi_0905 != "4")
    {
      Console.WriteLine("Aksi tidak tersedia / data penuh.");
      return;
    }
    int i_0905 = Pilih(daftarMember_0905, jumlahMember_0905, "ID/nama member");
    if (i_0905 == -1)
      return;
    Member m_0905 = daftarMember_0905[i_0905];
    if (aksi_0905 == "2")
    {
      m_0905.nama_0905 = InputTeks("Nama baru");
      m_0905.telepon_0905 = InputTeks("Telepon baru");
      Console.WriteLine("Perubahan disimpan.");
    }
    else if (aksi_0905 == "3")
      Hapus(daftarMember_0905, ref jumlahMember_0905, i_0905);
    else
      Console.WriteLine($"ID: {m_0905.kode_0905}\nNama: {m_0905.nama_0905}\nTelepon: {m_0905.telepon_0905}");
  }

  static void KelolaPromo()
  {
    Console.WriteLine("\n--- DAFTAR PROMO ---");
    for (int j_0905 = 0; j_0905 < jumlahPromo_0905; j_0905++)
      Console.WriteLine(
          $"{daftarPromo_0905[j_0905].kode_0905} | {daftarPromo_0905[j_0905].diskon_0905}% | s.d. {daftarPromo_0905[j_0905].berlaku_0905:yyyy-MM-dd}");
    string aksi_0905 = MenuAksi();
    if (aksi_0905 == "1" && jumlahPromo_0905 < daftarPromo_0905.Length)
    {
      string kode_0905 = KodeBaru(daftarPromo_0905, jumlahPromo_0905, "Kode promo");
      daftarPromo_0905[jumlahPromo_0905++] = new Promo
      {
        kode_0905 = kode_0905,
        nama_0905 = kode_0905,
        diskon_0905 = InputAngka("Diskon (%)", 1, 100),
        berlaku_0905 = InputTanggal("Masa berlaku")
      };
      Console.WriteLine("Promo berhasil disimpan.");
      return;
    }
    if (aksi_0905 != "2" && aksi_0905 != "3" && aksi_0905 != "4")
    {
      Console.WriteLine("Aksi tidak tersedia / data penuh.");
      return;
    }
    int i_0905 = Pilih(daftarPromo_0905, jumlahPromo_0905, "Kode promo");
    if (i_0905 == -1)
      return;
    Promo p_0905 = daftarPromo_0905[i_0905];
    if (aksi_0905 == "2")
    {
      p_0905.diskon_0905 = InputAngka("Diskon baru (%)", 1, 100);
      p_0905.berlaku_0905 = InputTanggal("Masa berlaku baru");
      Console.WriteLine("Perubahan disimpan.");
    }
    else if (aksi_0905 == "3")
      Hapus(daftarPromo_0905, ref jumlahPromo_0905, i_0905);
    else
      Console.WriteLine(
          $"{p_0905.kode_0905} | {p_0905.diskon_0905}% | s.d. {p_0905.berlaku_0905:yyyy-MM-dd}");
  }

  static void TampilPembayaran()
  {
    Console.WriteLine("\n--- METODE PEMBAYARAN ---");
    for (int i_0905 = 0; i_0905 < jumlahPembayaran_0905; i_0905++)
    {
      Console.WriteLine($"{daftarPembayaran_0905[i_0905].kode_0905} | {daftarPembayaran_0905[i_0905].nama_0905}");
    }
  }

  static void TampilLangkah(Pembayaran p_0905)
  {
    Console.WriteLine($"\n--- LANGKAH PEMBAYARAN {p_0905.nama_0905} ---");
    string[] langkah_0905 = p_0905.langkah_0905.Split(';');
    for (int i_0905 = 0; i_0905 < langkah_0905.Length; i_0905++)
    {
      Console.WriteLine($"{i_0905 + 1}. {langkah_0905[i_0905].Trim()}");
    }
  }

  static void KelolaPembayaran()
  {
    TampilPembayaran();
    string aksi_0905 = MenuAksi();
    if (aksi_0905 == "1" && jumlahPembayaran_0905 < daftarPembayaran_0905.Length)
    {
      string nama_0905 = KodeBaru(daftarPembayaran_0905, jumlahPembayaran_0905, "Nama metode");
      int nomor_0905 = 1;
      while (Cari(daftarPembayaran_0905, jumlahPembayaran_0905, "P" + nomor_0905) >= 0)
      {
        nomor_0905++;
      }
      daftarPembayaran_0905[jumlahPembayaran_0905++] = new Pembayaran
      {
        kode_0905 = "P" + nomor_0905,
        nama_0905 = nama_0905,
        langkah_0905 = InputTeks("Langkah pembayaran (pisahkan dengan ;)")
      };
      Console.WriteLine("Metode pembayaran berhasil disimpan.");
      return;
    }
    if (aksi_0905 != "2" && aksi_0905 != "3" && aksi_0905 != "4")
    {
      Console.WriteLine("Aksi tidak tersedia / data penuh.");
      return;
    }
    int i_0905 = Pilih(daftarPembayaran_0905, jumlahPembayaran_0905, "Kode/nama metode");
    if (i_0905 == -1)
      return;
    Pembayaran p_0905 = daftarPembayaran_0905[i_0905];
    if (aksi_0905 == "2")
    {
      p_0905.langkah_0905 = InputTeks("Langkah baru (pisahkan dengan ;)");
      Console.WriteLine("Perubahan disimpan.");
    }
    else if (aksi_0905 == "3")
      Hapus(daftarPembayaran_0905, ref jumlahPembayaran_0905, i_0905);
    else
      TampilLangkah(p_0905);
  }

  static void CetakTransaksi(Transaksi t_0905)
  {
    Console.WriteLine(
        $"{t_0905.kode_0905} | {t_0905.nama_0905} | {t_0905.layanan_0905} | {t_0905.jarak_0905} km | {t_0905.pembayaran_0905} | awal Rp{t_0905.hargaAwal_0905:N0} | diskon Rp{t_0905.diskon_0905:N0} | total Rp{t_0905.total_0905:N0}");
  }

  static void TampilTransaksi(string layanan_0905, bool hanyaDiskon_0905)
  {
    int jumlahTampil_0905 = 0;
    for (int i_0905 = 0; i_0905 < jumlahTransaksi_0905; i_0905++)
    {
      Transaksi t_0905 = daftarTransaksi_0905[i_0905];
      if (layanan_0905 != "" && !t_0905.layanan_0905.Equals(layanan_0905, StringComparison.OrdinalIgnoreCase))
        continue;
      if (hanyaDiskon_0905 && t_0905.diskon_0905 <= 0)
        continue;
      CetakTransaksi(t_0905);
      jumlahTampil_0905++;
    }
    Console.WriteLine($"Jumlah data: {jumlahTampil_0905}");
  }

  static void RiwayatTransaksi()
  {
    Console.WriteLine("\n--- RIWAYAT TRANSAKSI ---");
    TampilTransaksi("", false);
    if (jumlahTransaksi_0905 == 0)
      return;
    Console.WriteLine("1. Detail  2. Cari  3. Ubah  4. Hapus");
    string aksi_0905 = InputTeks("Aksi");
    if (aksi_0905 != "1" && aksi_0905 != "2" && aksi_0905 != "3" && aksi_0905 != "4")
    {
      Console.WriteLine("Aksi tidak tersedia.");
      return;
    }
    int i_0905 = Pilih(daftarTransaksi_0905, jumlahTransaksi_0905, "ID transaksi");
    if (i_0905 == -1)
      return;
    if (aksi_0905 == "3")
    {
      daftarTransaksi_0905[i_0905].nama_0905 = InputTeks("Nama pelanggan baru");
      Console.WriteLine("Perubahan disimpan.");
    }
    else if (aksi_0905 == "4")
      Hapus(daftarTransaksi_0905, ref jumlahTransaksi_0905, i_0905);
    else
      CetakTransaksi(daftarTransaksi_0905[i_0905]);
  }

  static double HitungPendapatan()
  {
    double pendapatan_0905 = 0;
    for (int i_0905 = 0; i_0905 < jumlahTransaksi_0905; i_0905++)
      pendapatan_0905 += daftarTransaksi_0905[i_0905].total_0905;
    return pendapatan_0905;
  }

  static void Laporan()
  {
    Console.WriteLine("\n1. Seluruh transaksi\n2. Pendapatan\n3. Berdasarkan layanan\n4. Pengguna diskon");
    switch (InputTeks("Pilih laporan"))
    {
      case "1":
        TampilTransaksi("", false);
        break;
      case "2":
        Console.WriteLine($"Total pendapatan: Rp{HitungPendapatan():N0}");
        break;
      case "3":
        TampilTransaksi(InputTeks("Nama layanan"), false);
        break;
      case "4":
        TampilTransaksi("", true);
        break;
      default:
        Console.WriteLine("Pilihan tidak tersedia.");
        break;
    }
    Console.Write("Tekan Enter untuk kembali ke Dashboard...");
    Console.ReadLine();
  }
}