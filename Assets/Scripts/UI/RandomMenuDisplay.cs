using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RandomMenuDisplay : MonoBehaviour
{
    [Header("Sem priraï 3 objekty riadkov menu")]
    public GameObject[] menuObjects; // 3 objekty, ktoré sa budú zapína/vypína

    [Header("Sem priraï TMP_Text komponenty z tıchto 3 objektov")]
    public TMP_Text[] menuTexts; // 3 textové polia pre zobrazenie menu

    [Header("Zoznam obedovıch menu")]
    [TextArea(2, 4)]
    public string[] menuOptions = new string[]
    {
        "Mexická polievka, kuracia polievka a 2 vypráané kuracie prsia s hranolkami a ryou.",
        "Paradajková polievka, vypráanı syr a hranolky.",
        "Cesnaková polievka, bravèovı rezeò a zemiaková kaša.",
        "Hovädzí vıvar, kurací steak a dusená rya.",
        "Kapustnica, segedínsky guláš a kned¾a.",
        "Šošovicová polievka, peèené kurèa a rya.",
        "Fazu¾ová polievka, vypráané kuracie stripsy a hranolky.",
        "Hubová polievka, bravèové na šave a tarhoòa.",
        "Slepaèí vıvar, kurací rezeò a zemiakovı šalát.",
        "Zeleninová polievka, karbonátok a zemiaky.",
        "Gulášová polievka, svieèková a kned¾a.",
        "Krupicová polievka, morèacie prsia a rya.",
        "Hrachová polievka, vypráanı karfiol a zemiaky.",
        "Drková polievka, bravèovı steak a americké zemiaky.",
        "Brokolicová polievka, kuracie soté a rya.",
        "Zemiaková polievka, peèená klobása a chlieb.",
        "Frankfurtská polievka, vypráaná ryba a zemiakovı šalát.",
        "Tekvicová polievka, špagety bolognese.",
        "Karfiolová polievka, kuracie rizoto.",
        "Demikát, bryndzové halušky.",

        // Ïalšie doplnené obedové menu
        "Rajèinová polievka s cestovinou, bravèovı perkelt a halušky.",
        "Slepaèí vıvar s rezancami, peèené kuracie stehno a rya.",
        "Šampiòónová polievka, vypráanı bravèovı rezeò a zemiakovı šalát.",
        "Fazu¾ová polievka s údenım mäsom, granadiersky pochod.",
        "Kapustová polievka, kurací paprikáš a cestovina.",
        "Cesnaèka s krutónmi, plnená paprika a kned¾a.",
        "Hovädzí vıvar, bravèové plátky na hubách a rya.",
        "Zeleninovı krém, morèací rezeò a puèené zemiaky.",
        "Gulášová polievka, peèené bravèové a dusená kapusta s kned¾ou.",
        "Hrachová polievka, šunkofleky a kyslá uhorka.",
        "Karfiolovı krém, kuracie prsia v syrovej omáèke a hranolky.",
        "Šošovicová polievka, bravèové na rasci a tarhoòa.",
        "Hubová polievka, vypráanı karfiol a varené zemiaky.",
        "Paradajková polievka s ryou, mäsové gu¾ky v omáèke a zemiaková kaša.",
        "Drková polievka, kurací gyros a hranolky.",
        "Zemiaková polievka, peèené morèacie prsia a rya.",
        "Kelová polievka, hovädzí guláš a domáca kned¾a.",
        "Frankfurtská polievka, zapekané cestoviny so syrom a šunkou.",
        "Cesnaková krémová polievka, kuracie kung pao a rya.",
        "Slepaèí vıvar, vypráanı syr a varené zemiaky s tatárskou omáèkou.",
        "Fazu¾ová polievka, bravèové vıpeèky a kapusta s kned¾ou.",
        "Brokolicová polievka, kurací rezeò a zemiaková kaša.",
        "Šampiòónová polievka, rizoto s kuracím mäsom a syrom.",
        "Kapustnica, lokše s peèenım mäsom.",
        "Hovädzí vıvar s peèeòovımi haluškami, svieèková na smotane a kned¾a.",
        "Tekvicová polievka, bravèovı steak a opekané zemiaky.",
        "Hrachová polievka s párkom, granatier a cvikla.",
        "Karfiolová polievka, vypráané kuracie stripsy a americké zemiaky.",
        "Zeleninová polievka, plnené kuracie prsia a rya.",
        "Rajèinová polievka, lasagne bolognese.",
        "Cesnaková polievka, segedínsky guláš a parená kned¾a.",
        "Fazu¾ová polievka na kyslo, buchty na pare.",
        "Hubovı krém, bravèové medailónky a zemiakové dukáty.",
        "Kurací vıvar, soté z bravèovej panenky a rya.",
        "Kapustová polievka s klobásou, francúzske zemiaky.",
        "Šošovicová polievka, peèená klobása a zemiaková kaša.",
        "Brokolicovı krém, morèacie soté a kuskus.",
        "Drková polievka, vypráaná ryba a zemiakovı šalát.",
        "Demikát, zemiakové pirohy s bryndzou.",
        "Hovädzí vıvar, kuracie na smotane a cestovina.",
        "Paradajková polievka, karbonátok a zemiakové pyré.",
        "Gulášová polievka, halušky s kapustou a slaninou.",
        "Zemiaková polievka, peèené kaèacie stehno a lokše.",
        "Kelová polievka, bravèovı rezeò a rya.",
        "Šampiòónová polievka, kuracie rizoto so zeleninou.",
        "Cesnaková polievka, hovädzie varené s chrenovou omáèkou a kned¾ou.",
        "Fazu¾ová polievka, vypráanı syr a hranolky.",
        "Slepaèí vıvar, peèené kuracie stehno a zemiakovı šalát.",
        "Hrachová polievka, bravèové soté a tarhoòa.",
        "Kapustnica, zemiakové placky s mäsovou zmesou.",
        "Rajèinová polievka, morèací rezeò a rya."
    };

    // Táto metóda sa spustí automaticky pri štarte objektu
    private void Start()
    {
        ShowRandomMenus();
    }

    // Metóda vyberie náhodnı poèet menu a zobrazí ich
    public void ShowRandomMenus()
    {
        // Kontrola, èi sú správne nastavené presne 3 objekty a 3 texty
        if (menuObjects.Length != 3 || menuTexts.Length != 3)
        {
            Debug.LogError("Musíš priradi presne 3 menuObjects a 3 menuTexts.");
            return;
        }

        // Kontrola, èi máme aspoò 3 monosti menu
        if (menuOptions.Length < 3)
        {
            Debug.LogError("Mal by si ma aspoò 3 monosti menu.");
            return;
        }

        // Najprv skryjeme všetky 3 objekty
        foreach (GameObject obj in menuObjects)
        {
            obj.SetActive(false);
        }

        // Náhodne vyberieme, ko¾ko menu sa zobrazí (1 a 3)
        int countToShow = Random.Range(1, 4);

        // Vytvoríme zoznam indexov objektov 0, 1, 2 a premiešame ho
        List<int> objectIndexes = new List<int> { 0, 1, 2 };
        Shuffle(objectIndexes);

        // Vytvoríme zoznam indexov všetkıch menu moností
        List<int> menuIndexes = new List<int>();
        for (int i = 0; i < menuOptions.Length; i++)
            menuIndexes.Add(i);

        // Premiešame zoznam menu, aby bol vıber náhodnı
        Shuffle(menuIndexes);

        // Zobrazíme náhodne vybranı poèet menu
        for (int i = 0; i < countToShow; i++)
        {
            int objIndex = objectIndexes[i];
            int menuIndex = menuIndexes[i];

            // Zapneme objekt a nastavíme mu náhodnı text menu
            menuObjects[objIndex].SetActive(true);
            menuTexts[objIndex].text = menuOptions[menuIndex];
        }
    }

    // Pomocná metóda na premiešanie zoznamu indexov
    private void Shuffle(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            int temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}