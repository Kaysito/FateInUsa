using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public sealed class PrologueJourney2026 : MonoBehaviour {
 [SerializeField] private Transform player; [SerializeField] private GameObject[] lostObjects; [SerializeField] private ProloguePracticeDummy2026 dummy; [SerializeField] private Sprite woundedCarlos; [SerializeField] private Sprite joseSprite; [SerializeField] private Sprite ethanSprite;
 private bool[] found; private bool practiced,ending,introFinished,boxingConversationPlayed,conversationRunning; private TMP_Text objective,prompt,dialogue; private Canvas canvas; private SpriteRenderer playerSprite;
 public void Configure(Transform p,GameObject[] items,ProloguePracticeDummy2026 d,Sprite hurt,Sprite jose,Sprite ethan){player=p;lostObjects=items;dummy=d;woundedCarlos=hurt;joseSprite=jose;ethanSprite=ethan;}
 private void Start(){found=new bool[lostObjects.Length];playerSprite=player.GetComponentInChildren<SpriteRenderer>();dummy.Hit+=OnDummyHit;CreateUI();StartCoroutine(Intro());}
 private void OnDestroy(){if(dummy)dummy.Hit-=OnDummyHit;}
 private IEnumerator Intro(){Show("Carlos: Vamos a ayudar a recoger las cosas del barrio.",PrologueEmotion.Feliz);yield return new WaitForSeconds(4);Show("Muévete con A/D o flechas. Salta con espacio. Interactúa con E.");yield return new WaitForSeconds(5);Show("");introFinished=true;}
 private IEnumerator BoxingBanter(){conversationRunning=true;Show("Carlos: Oye, José, ¿sigues yendo a boxeo o ya lo dejaste como todo lo que empiezas?",PrologueEmotion.Burlon);yield return new WaitForSeconds(6);if(ending)yield break;Show("José: Ja, ja... Esta vez sí sigo. ¿Quieres comprobarlo?",PrologueEmotion.Feliz);yield return new WaitForSeconds(5);if(!ending)Show("");conversationRunning=false;}
 private void OnDummyHit(){practiced=true;}
 private int Count(){int n=0;foreach(bool b in found)if(b)n++;return n;}
 private void Update(){if(!player||ending)return;int count=Count();objective.text=count<lostObjects.Length?"Objetos perdidos: "+count+" / "+lostObjects.Length:!practiced?"Practica con el saco: clic izquierdo":"Ve al punto de encuentro →";prompt.text="";for(int i=0;i<lostObjects.Length;i++){if(found[i]||!lostObjects[i])continue;float dx=Mathf.Abs(player.position.x-lostObjects[i].transform.position.x);if(dx<1.3f){prompt.text="E — recoger objeto";if(Input.GetKeyDown(KeyCode.E)) TryCollect(i);break;}}
 if(introFinished&&!boxingConversationPlayed&&Mathf.Abs(player.position.x-dummy.transform.position.x)<2.5f){boxingConversationPlayed=true;StartCoroutine(BoxingBanter());}
 if(!practiced&&Mathf.Abs(player.position.x-dummy.transform.position.x)<2f)prompt.text="Clic izquierdo — golpear el saco";
 if(introFinished&&!conversationRunning&&count==lostObjects.Length&&practiced&&player.position.x>42f){ending=true;StartCoroutine(Finale());}}
 public bool TryCollect(int i){if(ending||found==null||i<0||i>=found.Length||found[i]||!lostObjects[i]||Mathf.Abs(player.position.x-lostObjects[i].transform.position.x)>=1.3f)return false;found[i]=true;lostObjects[i].SetActive(false);return true;}
 private IEnumerator Finale(){var motor=player.GetComponent<CharacterMotor2D>();if(motor)motor.SetInputEnabled(false);var body=player.GetComponent<Rigidbody2D>();if(body)body.linearVelocity=Vector2.zero;prompt.text="";objective.text="";
 Spawn("José",joseSprite,player.position.x+1.7f,1.55f);Spawn("Ethan Ward",ethanSprite,player.position.x+3.5f,1.65f);
 Show("José: Carlos, tenemos que irnos.",PrologueEmotion.Preocupado);yield return new WaitForSeconds(3.5f);Show("Ethan Ward: ¡Alto! No se muevan.",PrologueEmotion.Enojado);yield return new WaitForSeconds(4);Show("Se escucha un disparo.");yield return new WaitForSeconds(2);
 if(playerSprite&&woundedCarlos){var animator=player.GetComponent<Animator>();if(animator)animator.enabled=false;playerSprite.sprite=woundedCarlos;float h=woundedCarlos.bounds.size.y*Mathf.Abs(playerSprite.transform.lossyScale.y);if(h>0)playerSprite.transform.localScale*=.55f/h; if(body)body.simulated=false;playerSprite.transform.position+=Vector3.up*(-playerSprite.bounds.min.y);}
 Show("José: ¡Carlos! Aguanta... estaré contigo.",PrologueEmotion.Preocupado);yield return new WaitForSeconds(4);Show("Carlos: José... busca la verdad.",PrologueEmotion.Herido);yield return new WaitForSeconds(4);Show("FIN DEL PRÓLOGO\nLa investigación de José comienza en el capítulo 1.");var state=GameSessionState.Current;if(state){state.SetCarlosPrologueCompleted();state.SetActiveProtagonist(ActiveProtagonist.Jose);}}
 private void Spawn(string name,Sprite sprite,float x,float h){if(!sprite)return;var g=new GameObject(name,typeof(SpriteRenderer));var r=g.GetComponent<SpriteRenderer>();r.sprite=sprite;r.sortingOrder=8;r.flipX=name=="Ethan Ward";float scale=h/sprite.bounds.size.y;g.transform.localScale=Vector3.one*scale;g.transform.position=new Vector3(x,-sprite.bounds.min.y*scale,0);}
 private void Show(string text, PrologueEmotion emotion=PrologueEmotion.Neutral){var presentation=GetComponent<ProloguePresentation2026>();if(presentation)presentation.SetNextEmotion(emotion);dialogue.text=text;dialogue.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(text));}
 private TMP_Text Text(string name,Transform parent,Vector2 anchor,Vector2 position,Vector2 size,int font){var g=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(parent,false);var rt=g.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=anchor;rt.pivot=anchor;rt.anchoredPosition=position;rt.sizeDelta=size;var t=g.GetComponent<TextMeshProUGUI>();t.fontSize=font;t.color=Color.white;t.raycastTarget=false;return t;}
 private void CreateUI(){var go=new GameObject("Interfaz prologo",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;var scale=go.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1280,720);objective=Text("Objetivo",go.transform,new Vector2(0,1),new Vector2(25,-25),new Vector2(620,60),25);prompt=Text("Interaccion",go.transform,new Vector2(.5f,0),new Vector2(0,40),new Vector2(600,50),24);prompt.alignment=TextAlignmentOptions.Center;var panel=new GameObject("Fondo dialogo",typeof(RectTransform),typeof(UnityEngine.UI.Image));panel.transform.SetParent(go.transform,false);var rect=panel.GetComponent<RectTransform>();rect.anchorMin=new Vector2(.08f,.12f);rect.anchorMax=new Vector2(.92f,.27f);rect.offsetMin=rect.offsetMax=Vector2.zero;panel.GetComponent<UnityEngine.UI.Image>().color=new Color(0,0,0,.78f);dialogue=Text("Dialogo",panel.transform,new Vector2(.5f,.5f),Vector2.zero,new Vector2(950,90),26);dialogue.alignment=TextAlignmentOptions.Center;panel.SetActive(false);}
}








