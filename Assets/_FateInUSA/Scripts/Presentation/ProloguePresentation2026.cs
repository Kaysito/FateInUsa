using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum PrologueEmotion { Neutral, Feliz, Burlon, Herido, Preocupado, Enojado, Triste, Sorpresa, Decidido, Satisfecho, Sospecha, Desprecio }

[Serializable] public sealed class ProloguePortraitVariant { public string character; public PrologueEmotion emotion; public Sprite sprite; }

/// <summary>Presentation layer for the playable prologue; health follows the existing Health component.</summary>
public sealed class ProloguePresentation2026 : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Sprite carlos, jose, ethan, carlosHurt, joseWorried, ethanAngry;
    [SerializeField] private ProloguePortraitVariant[] variants = Array.Empty<ProloguePortraitVariant>();
    private PrologueEmotion nextEmotion = PrologueEmotion.Neutral;
    private UnityEngine.UI.Image fill, portrait, previousPortrait;
    private Coroutine portraitTransition;
    private TMP_Text healthText, speaker, dialogue, prompt;
    private GameObject portraitFrame;
    private string lastDialogue;
    private bool initialized;

    public void Configure(Health value, Sprite c, Sprite j, Sprite e, Sprite ch, Sprite jw, Sprite ea)
    { health=value; carlos=c; jose=j; ethan=e; carlosHurt=ch; joseWorried=jw; ethanAngry=ea; }

    public void ConfigureVariants(ProloguePortraitVariant[] value) { variants = value ?? Array.Empty<ProloguePortraitVariant>(); }
    public void SetNextEmotion(PrologueEmotion value) { nextEmotion = value; }

    private void LateUpdate()
    {
        if (!initialized) { var root=GameObject.Find("Interfaz prologo"); if (!root) return; Setup(root); }
        if (!dialogue) return;
        if (lastDialogue != dialogue.text) { lastDialogue=dialogue.text; UpdatePortrait(lastDialogue); }
        if (prompt) prompt.gameObject.SetActive(!dialogue.transform.parent.gameObject.activeSelf);
    }
    private void OnDestroy(){if(health)health.HealthChanged-=RefreshHealth;}
    private static UnityEngine.UI.Image Box(string name, Transform parent, Vector2 min, Vector2 max, Vector2 lower, Vector2 upper, Color color)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Image));go.transform.SetParent(parent,false);
        var rt=go.GetComponent<RectTransform>();rt.anchorMin=min;rt.anchorMax=max;rt.offsetMin=lower;rt.offsetMax=upper;
        var img=go.GetComponent<UnityEngine.UI.Image>();img.color=color;img.raycastTarget=false;return img;
    }
    private static TMP_Text Label(string name,Transform parent,Vector2 min,Vector2 max,Vector2 lower,Vector2 upper,float size)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));go.transform.SetParent(parent,false);
        var rt=go.GetComponent<RectTransform>();rt.anchorMin=min;rt.anchorMax=max;rt.offsetMin=lower;rt.offsetMax=upper;
        var t=go.GetComponent<TextMeshProUGUI>();t.color=Color.white;t.fontSize=size;t.raycastTarget=false;return t;
    }
    private static Sprite CreateDialogueFrame()
    {
        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = "Marco de diálogo";
        texture.filterMode = FilterMode.Point;
        var dark = new Color32(75, 54, 57, 255);
        var border = new Color32(145, 105, 86, 255);
        var highlight = new Color32(250, 231, 195, 255);
        var cream = new Color32(231, 215, 186, 255);
        var shadow = new Color32(210, 184, 158, 255);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
        {
            int dx = x < 12 ? 12-x : x > 51 ? x-51 : 0;
            int dy = y < 12 ? 12-y : y > 51 ? y-51 : 0;
            int dist = dx*dx + dy*dy;
            int edge = Mathf.Min(Mathf.Min(x,size-1-x),Mathf.Min(y,size-1-y));
            Color32 color;
            if (dist > 144) color = new Color32(0,0,0,0);
            else if (dist > 105 || edge < 3) color = dark;
            else if (dist > 65 || edge < 6) color = border;
            else if (y > 55) color = highlight;
            else if (y < 8) color = shadow;
            else color = cream;
            texture.SetPixel(x,y,color);
        }
        texture.Apply();
        return Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(14,14,14,14));
    }
    private void Setup(GameObject root)
    {
        var canvas=root.GetComponent<Canvas>();canvas.overrideSorting=true;canvas.sortingOrder=1000;
        var objective=GameObject.Find("Objetivo").GetComponent<TMP_Text>();var o=objective.rectTransform;o.anchorMin=o.anchorMax=new Vector2(1,1);o.pivot=new Vector2(1,1);o.anchoredPosition=new Vector2(-28,-25);o.sizeDelta=new Vector2(650,60);objective.alignment=TextAlignmentOptions.TopRight;
        prompt=GameObject.Find("Interaccion").GetComponent<TMP_Text>();prompt.fontSize=22;
        var panel=GameObject.Find("Fondo dialogo");if(!panel){foreach(Transform child in root.transform)if(child.name=="Fondo dialogo")panel=child.gameObject;}
        if(!panel)return;
        var frame=panel.GetComponent<UnityEngine.UI.Image>();frame.sprite=CreateDialogueFrame();frame.type=UnityEngine.UI.Image.Type.Sliced;frame.color=Color.white;
        var p=panel.GetComponent<RectTransform>();p.anchorMin=new Vector2(.08f,.09f);p.anchorMax=new Vector2(.92f,.31f);p.offsetMin=p.offsetMax=Vector2.zero;
        dialogue=panel.GetComponentInChildren<TMP_Text>(true);var d=dialogue.rectTransform;d.anchorMin=Vector2.zero;d.anchorMax=Vector2.one;d.offsetMin=new Vector2(30,20);d.offsetMax=new Vector2(-320,-38);dialogue.fontSize=26;dialogue.color=new Color(.13f,.11f,.16f,1);dialogue.alignment=TextAlignmentOptions.MidlineLeft;
        var border=Box("Marco retrato",panel.transform,new Vector2(1,0),new Vector2(1,0),new Vector2(-320,0),new Vector2(-18,310),Color.clear);portraitFrame=border.gameObject;
        portrait=Box("Retrato",border.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,Color.white);portrait.preserveAspect=true;
        previousPortrait=Box("Retrato anterior",border.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,Color.clear);previousPortrait.preserveAspect=true;
        var namePlate=Box("Placa de nombre",panel.transform,new Vector2(0,1),new Vector2(0,1),new Vector2(24,-38),new Vector2(224,-5),new Color(.68f,.46f,.34f,1));namePlate.transform.SetAsFirstSibling();
        speaker=Label("Personaje",panel.transform,new Vector2(0,1),new Vector2(1,1),new Vector2(30,-34),new Vector2(-320,-6),21);speaker.color=new Color(1f,.95f,.83f,1);
        var bg=Box("Vida marco",root.transform,new Vector2(0,1),new Vector2(0,1),new Vector2(25,-70),new Vector2(255,-25),new Color(.08f,.07f,.1f,.95f));
        Box("Vida borde",bg.transform,Vector2.zero,Vector2.one,new Vector2(3,3),new Vector2(-3,-3),new Color(.45f,.34f,.26f,1));
        var track=Box("Vida fondo",bg.transform,Vector2.zero,Vector2.one,new Vector2(7,7),new Vector2(-7,-7),new Color(.18f,.10f,.12f,1));
        fill=Box("Vida nivel",track.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,new Color(.78f,.20f,.20f,1));fill.sprite=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f));fill.type=UnityEngine.UI.Image.Type.Filled;fill.fillMethod=UnityEngine.UI.Image.FillMethod.Horizontal;
        healthText=Label("Vida texto",bg.transform,Vector2.zero,Vector2.one,new Vector2(8,3),new Vector2(-8,-3),20);healthText.alignment=TextAlignmentOptions.Center;
        if(health){health.HealthChanged+=RefreshHealth;RefreshHealth(health);}initialized=true;UpdatePortrait(dialogue.text);
    }
    private void RefreshHealth(Health h){if(!fill||!h)return;fill.fillAmount=h.Maximum>0?(float)h.Current/h.Maximum:0;healthText.text="VIDA  "+h.Current+" / "+h.Maximum;}
    private Sprite Resolve(string character, PrologueEmotion emotion, Sprite fallback)
    {
        foreach (var variant in variants)
            if (variant != null && variant.character == character && variant.emotion == emotion && variant.sprite)
                return variant.sprite;
        return fallback;
    }
    private IEnumerator CrossFade(Sprite oldSprite, Sprite nextSprite)
    {
        previousPortrait.sprite=oldSprite;
        portrait.sprite=nextSprite;
        var oldColor=Color.white; oldColor.a=oldSprite ? 1f : 0f;
        var newColor=Color.white; newColor.a=0f;
        previousPortrait.color=oldColor; portrait.color=newColor;
        const float duration=.15f;
        float t=0f;
        while(t<duration)
        {
            t+=Time.unscaledDeltaTime;
            float a=Mathf.Clamp01(t/duration);
            oldColor.a=oldSprite ? 1f-a : 0f; newColor.a=a;
            previousPortrait.color=oldColor; portrait.color=newColor;
            yield return null;
        }
        oldColor.a=0; previousPortrait.color=oldColor;portrait.color=Color.white;portraitTransition=null;
    }
    private void UpdatePortrait(string text)
    {
        if(!portrait)return;string name="";Sprite chosen=null;
        if(text.StartsWith("Carlos:")){name="CARLOS";chosen=Resolve("Carlos",nextEmotion,carlos);}
        else if(text.StartsWith("José:")){name="JOSÉ";chosen=Resolve("José",nextEmotion,jose);}
        else if(text.StartsWith("Ethan Ward:")){name="ETHAN WARD";chosen=Resolve("Ethan",nextEmotion,ethan);}
        bool wasVisible=portraitFrame.activeSelf;Sprite old=portrait.sprite;portraitFrame.SetActive(chosen);if(chosen && (old!=chosen || !wasVisible)){if(portraitTransition!=null)StopCoroutine(portraitTransition);portraitTransition=StartCoroutine(CrossFade(wasVisible?old:null,chosen));}speaker.text=name; if(!string.IsNullOrEmpty(name)){int colon=text.IndexOf(":");if(colon>=0){dialogue.text=text.Substring(colon+1).TrimStart();lastDialogue=dialogue.text;}}
        var d=dialogue.rectTransform;d.offsetMin=new Vector2(30,20);d.offsetMax=new Vector2(chosen?-320:-30,-38);
    }
}






