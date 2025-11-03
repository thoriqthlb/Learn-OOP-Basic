Mahasiswa mhs1 = new Mahasiswa();
mhs1.nama = "Thoriq";
mhs1.semester = 5;
Console.WriteLine(mhs1.nama);
mhs1.Belajar();

Mobil bmw = new Mobil();
bmw.warna = "Hitam";
bmw.kecepatanMaks = 200;
Console.WriteLine(bmw.warna);
bmw.Jalan();

class Mahasiswa
{
    public string? nama;
    public int semester;

    public void Belajar()
    {
        Console.WriteLine("sedang belajar OOP...");
    }
}

class Mobil
{
    public string? warna;
    public int kecepatanMaks;

    public void Jalan()
    {
        Console.WriteLine("Mobil sedang berjalan");
    }

}