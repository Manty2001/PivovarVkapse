using System.Collections.ObjectModel;
namespace PivovarVkapse;

public partial class MainPage : ContentPage
{
	public ObservableCollection <Beer> Beers {get; set;}

	public MainPage()
	{
		InitializeComponent();
		Beers = new ObservableCollection<Beer>
		{
			new Beer
			{
				Id = 1,
				Name = "Krahulík 11°",
				Style = "Ležák",
				ExtractOriginalWort = 11,
				AlkoholByVolume = 4.6,
				Description = "Spojení pitelnosti desítky a chuťové plnosti dvanáctky, to je Krahulík 11 – náš ležák pro nerozhodné. Díky kombinaci moderních českých odrůd chmele Saaz Shine a Harmonie je i při vysoké aromatičnosti velmi elegantní. Čekejte hořkost, bylinné aroma a suché, perlivé tělo. ",
				ImageUrl = "https://pivovarzichovec.cz/wp-content/uploads/2026/04/etiketa_krahulik_4000x5000_500ml-scaled.png",
			},
			new Beer
			{
				Id = 2,
				Name = "NEO 12°",
				Style = "Ležák",
				ExtractOriginalWort = 12,
				AlkoholByVolume = 5.1,
				Description = "Voňavý ležák s moderními americkými chmely Loral a Idaho 7. Chmelová pecka v čistém ležákovém těle. Citrusy, lehká bylinnost a suchý, extrémně pitelný profil.",
				ImageUrl = "https://pivovarzichovec.cz/wp-content/uploads/2026/06/mockup_plechovka_neo-scaled.png",
			},
			new Beer
			{
				Id = 3,
				Name = "Pšenice 12°",
				Style = "Ležák",
				ExtractOriginalWort = 12,
				AlkoholByVolume = 5.1,
				Description = "Ochutnejte naší interpretaci klasického německého pšeničného piva. Zajeli jsme si do slavného bavorského pivovaru Weihenstephaner pro kvasinky, které zapůjčují našemu pivu opravdu autentický fermentační profil plný tónů banánu a hřebíčku.", 
				ImageUrl = "https://pivovarzichovec.cz/wp-content/uploads/2026/06/mockup_psenice-scaled.png",
			},
			new Beer
			{
				Id = 4,
				Name = "Juicy Lucy 15°",
				Style = "NEIPA",
				ExtractOriginalWort = 15,
				AlkoholByVolume = 6.5,
				Description = "Jedna z našich prvních IPA stylu New England.  Díky bohatému chmelení za studena americkými odrůdami chmelu vás okouzlí svojí vysokou ovocností a nízkou hořkostí. Podíl ovesných vloček a pšenice pak utváří příjemné krémové tělo, které dokonale schová patnáctistupňovou sílu. ",
				ImageUrl = "https://pivovarzichovec.cz/wp-content/uploads/2026/04/mockup_juicy_lucy_4000x5000_500ml-scaled.png",
			},
			new Beer
			{
				Id = 5,
				Name = "Nectar of happiness 17°",
				Style = "NEIPA",
				ExtractOriginalWort = 17,
				AlkoholByVolume = 7,
				Description = "Vlajková loď naší snahy o nejvoňavější piva stylu IPA. Nectar je jedno-chmelová IPA s jasným cílem: Ztělesnění aroma a chuti oblíbeného chmelu Citra a to s minimální hořkostí a hutným tělem. Získá si vás neuvěřitelně ovocnou, citrusovou a tropickou vůní a chutí. ",
				ImageUrl = "https://pivovarzichovec.cz/wp-content/uploads/2026/04/mockup_nectar_of_happiness_4000x5000_500ml-scaled.png",
            },
            new Beer
			{
                Id = 6,
                Name = "Like a Pickle Shot 12°",
                Style = "GOSE",
                ExtractOriginalWort = 12,
                AlkoholByVolume = 5.1,
                Description ="Like a Pickle Shot vychází z oblíbené kombinace bourbonu a kyselé okurky. Chtěli jsme tenhle známý barový zážitek převést do piva, proto jsme jako základ zvolili gose, tedy lehce kyselý a jemně slaný styl, který se s okurkovým lákem přirozeně potkává.",
                ImageUrl = "https://pivovarzichovec.cz/wp-content/uploads/2025/07/like-a-pickle-shot-mockup-500-scaled.png",
            },
        };
		BindingContext = this;
	}


	private async void OnBeerSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Beer selectedBeer)
        {
            await DisplayAlert(
                selectedBeer.Name, 
                $"{selectedBeer.Description}\n\nStupňovitost: {selectedBeer.ExtractOriginalWort}°\nAlkohol: {selectedBeer.AlkoholByVolume}%", 
                "Zavřít"
            );

            ((CollectionView)sender).SelectedItem = null;
        }
    }
}


