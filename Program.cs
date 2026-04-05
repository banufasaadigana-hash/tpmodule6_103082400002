using tpmodule6_103082400002;

SayaTubeVideo video = new SayaTubeVideo("Tutorial Design By Contract – MUHAMMADBHANUFASHAADHIGANA_PRAKTIKAN");
video.PrintVideoDetails();

// Uji prekondisi judul
try
{
    SayaTubeVideo invalid = new SayaTubeVideo(new string('A', 101));
}
catch (Exception e)
{
    Console.WriteLine("Prekondisi judul: " + e.Message);
}

// Uji prekondisi increment
try
{
    video.IncreasePlayCount(15000000);
}
catch (Exception e)
{
    Console.WriteLine("Prekondisi increment: " + e.Message);
}

// Uji overflow dengan loop
for (int i = 0; i < 1000; i++)
{
    video.IncreasePlayCount(10000000);
}
video.PrintVideoDetails();