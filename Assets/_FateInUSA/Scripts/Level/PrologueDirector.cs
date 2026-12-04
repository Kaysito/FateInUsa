using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class PrologueDirector : MonoBehaviour
{
    [SerializeField] private PrologueCharacterController carlos;
    [SerializeField] private TMP_Text caption;
    [SerializeField] private SpriteRenderer fadeOverlay;
    [SerializeField] private string nextScene = "Assets/_FateInUSA/Scenes/Level01_BarrioLogan.unity";
    [SerializeField, Min(0.1f)] private float messageDuration = 2.2f;
    private bool ending;

    private IEnumerator Start()
    {
        SetOverlayAlpha(0f);
        caption.text = "PRÓLOGO — LA ÚLTIMA NOTA DE VOZ";
        yield return new WaitForSeconds(2f);
        caption.text = "A / D para caminar     ESPACIO para saltar\nAcompaña a José hasta el restaurante";
        yield return new WaitForSeconds(4f);
        caption.text = string.Empty;
    }

    public void Bind(PrologueCharacterController player, TMP_Text message, SpriteRenderer overlay)
    {
        carlos = player;
        caption = message;
        fadeOverlay = overlay;
    }

    public void BeginFinalSequence()
    {
        if (ending) return;
        ending = true;
        StartCoroutine(FinalSequence());
    }

    private IEnumerator FinalSequence()
    {
        carlos.SetInputEnabled(false);
        yield return FadeTo(0.55f, 0.6f);
        yield return ShowMessage("CARLOS\nJosé, escucha esto. Si algo sale mal, el teléfono tiene la verdad.");
        yield return ShowMessage("Una patrulla se detiene frente al restaurante.");
        yield return ShowMessage("Una orden. Un movimiento malinterpretado. Un disparo rompe la tarde.");
        yield return ShowMessage("Carlos cae. El teléfono, en el asfalto, sigue grabando.");
        yield return ShowMessage("JOSÉ\nNo voy a dejar que cambien lo que pasó.");
        yield return ShowMessage("Ahora controlas a José. Reúne las pruebas y encuentra la verdad.");
        yield return FadeTo(1f, 1.2f);
        SceneManager.LoadScene(nextScene);
    }

    private IEnumerator ShowMessage(string message)
    {
        caption.text = message;
        yield return new WaitForSeconds(messageDuration);
    }

    private IEnumerator FadeTo(float target, float duration)
    {
        float start = fadeOverlay.color.a;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            SetOverlayAlpha(Mathf.Lerp(start, target, elapsed / duration));
            yield return null;
        }
        SetOverlayAlpha(target);
    }

    private void SetOverlayAlpha(float alpha)
    {
        Color color = fadeOverlay.color;
        color.a = alpha;
        fadeOverlay.color = color;
    }
}
