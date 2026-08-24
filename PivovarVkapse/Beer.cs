using System.Dynamic;

namespace PivovarVkapse;

public class Beer
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;  //název piva
    public string Style {get; set;} = string.Empty;  //druh piva (ležák, ipa, neipa, sour, atd.)
    public double AlkoholByVolume {get; set;}   //obsah alkoholu ABV v %
    public int ExtractOriginalWort {get; set;}   //stupně (10°, 11°, 12°, atd)
    //public int BitterUnits {get; set;}   //hořskost podle IBU 
    public string Description {get; set;} = string.Empty;  //popis piva 
    public string ImageUrl {get; set;} = string.Empty; //obrázek piva/neboli odkaz k obrázku

}
