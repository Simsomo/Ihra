using UnityEngine;
using UnityEngine.UI;

public class BigPhoneController : MonoBehaviour
{
    [Header("Avatar")]
    [SerializeField] private Image avatarImage;

    [Header("Profilové obrázky")]
    [SerializeField] private Sprite[] profilePictures;

    void Awake()
    {
        // Ak nie je avatarImage nastavený v Inspectore,
        // skúsime ho automaticky nájsť podľa názvu objektu
        if (avatarImage == null)
        {
            Transform found = FindDeepChild(transform, "Profil_picture");
            if (found != null)
                avatarImage = found.GetComponent<Image>();

            if (avatarImage != null)
                Debug.Log("BigPhoneController: Auto-found Profil_picture Image.");
            else
                Debug.LogError("BigPhoneController: Could not find Profil_picture Image!");
        }
    }

    private Transform FindDeepChild(Transform parent, string name)
    {
        // Rekurzívne prehľadá všetkých potomkov objektu,
        // kým nenájde child s daným názvom
        foreach (Transform child in parent)
        {
            if (child.name == name) return child;

            Transform result = FindDeepChild(child, name);
            if (result != null) return result;
        }

        return null;
    }

    public void SetAvatar(Sprite sprite)
    {
        // Ak UI Image neexistuje, vypíšeme chybu
        if (avatarImage == null)
        {
            Debug.LogError("SetAvatar: avatarImage is NULL!");
            return;
        }

        // Ak prišiel konkrétny sprite, rovno ho nastavíme
        if (sprite != null)
        {
            avatarImage.sprite = sprite;
            Debug.Log($"SetAvatar: avatar set to {sprite.name}");
            return;
        }

        // Ak sprite neprišiel, ale máme zoznam profilových obrázkov,
        // vyberieme náhodný fallback avatar
        if (profilePictures != null && profilePictures.Length > 0)
        {
            int index = Random.Range(0, profilePictures.Length);
            avatarImage.sprite = profilePictures[index];
            Debug.Log($"SetAvatar: fallback random avatar → {profilePictures[index].name}");
        }
        else
        {
            Debug.LogWarning("SetAvatar: sprite is NULL and profilePictures is empty.");
        }
    }

    public void OnYesClicked()
    {
        // Nájdeme DeliveryManager v scéne
        DeliveryManager deliveryManager = FindObjectOfType<DeliveryManager>();

        // Ak existuje, spustíme delivery misiu
        if (deliveryManager != null)
            deliveryManager.StartDeliveryMission();
        else
            Debug.LogWarning("DeliveryManager not found!");

        // Zavrieme telefón
        gameObject.SetActive(false);
    }

    public void OnNoClicked()
    {
        // Zavrieme telefón
        gameObject.SetActive(false);

        // Ak existuje PhonePopup singleton, naplánujeme ďalší popup
        if (PhonePopup.Instance != null)
            PhonePopup.Instance.ScheduleNextPopup();
    }

    public void OnCloseClicked()
    {
        // Zavrieme telefón
        gameObject.SetActive(false);

        // Ak existuje PhonePopup singleton, naplánujeme ďalší popup
        if (PhonePopup.Instance != null)
            PhonePopup.Instance.ScheduleNextPopup();
    }
}