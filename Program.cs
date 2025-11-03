//Objek 1 Mahasiswa
Mahasiswa mhs1 = new Mahasiswa();
mhs1.nama = "Thoriq";
mhs1.semester = 5;

//Console.WriteLine(mhs1.nama);
//mhs1.Belajar();

//Objek 2 Mobil
Mobil bmw = new Mobil();
bmw.warna = "Hitam";

bmw.SetKecepatan(-200);
Console.WriteLine(bmw.GetKecepatan());
bmw.Jalan();

//Objek 3 Buku
Buku novel = new Buku();
novel.judul = "Madilog";
novel.penulis = "Tan Malaka";
novel.jumlahHalaman = 195;

Buku komik = new Buku();
komik.judul = "Si Juki";
komik.penulis = "Faza Meonk";
komik.jumlahHalaman = 100;

//Console.WriteLine(komik.jumlahHalaman);
//komik.Baca();

//Class 1 Mahasiswa
class Mahasiswa
{
    public string? nama; //public bisa diubah di luar
    public int semester;

    public void Belajar()
    {
        Console.WriteLine("sedang belajar OOP...");
    }
}

//Class 2 Mobil
class Mobil
{
    public string? warna;
    private int kecepatanMaks; //private hanya bisa diubah di dalam

    public void Jalan()
    {
        Console.WriteLine("Mobil sedang berjalan.");
    }
    public void SetKecepatan(int kecepatanBaru)
    {
        if (kecepatanBaru > 0)
        {
            kecepatanMaks = kecepatanBaru;
        }
        else
        {
            Console.WriteLine("Kecepatan harus di atas 0!");
        }
    }

    public int GetKecepatan()
    {
        return kecepatanMaks;
    }

}

//Class 3 Buku
class Buku
{
    public string? judul;
    public string? penulis;
    public int jumlahHalaman;

    public void Baca()
    {
        Console.WriteLine("Buku " + judul + " sedang dibaca.");
    }
}