public class YatayHareketKomutu : ICommand
{
    private readonly OyuncuHareket _alici;
    private readonly float _yon;

    public YatayHareketKomutu(OyuncuHareket alici, float yon)
    {
        _alici = alici;
        _yon = yon;
    }

    public void Execute()
    {
        _alici.YatayHareketEt(_yon);
    }
}