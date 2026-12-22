using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>Station geometry is immutable; only separate steam and coffee effects animate.</summary>
    public sealed class WorkBrewingEffect
    {
        readonly Image host;
        readonly RectTransform root;
        readonly Image[] steam = new Image[2];
        readonly Image stream;
        Sprite puff;
        bool female;
        int frame;
        Rect lastArea;
        Vector2 lastCell;
        bool layoutDirty = true;
        static readonly float[] opacity={.15f,.8f,.55f,.25f};
        public WorkBrewingEffect(Image image)
        {
            host=image;
            root=UIKit.Rect("BrewingEffects",image.transform);
            root.anchorMin=root.anchorMax=new Vector2(.5f,.5f);
            for(int i=0;i<steam.Length;i++)
            {
                var rect=UIKit.Rect("Steam_"+i,root);
                rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
                steam[i]=rect.gameObject.AddComponent<Image>();
                steam[i].preserveAspect=true;steam[i].raycastTarget=false;
            }
            var coffee=UIKit.Rect("CoffeeStream",root);
            coffee.anchorMin=coffee.anchorMax=new Vector2(.5f,.5f);
            stream=coffee.gameObject.AddComponent<Image>();stream.raycastTarget=false;
        }
        public void Show(bool active,int index,bool isFemale)
        {
            if(!root) return;
            if(root.gameObject.activeSelf != active) root.gameObject.SetActive(active);
            frame=index;female=isFemale;
            layoutDirty=true;
            if(!active) return;
            if(!puff || !puff.texture)
            {
                var texture=Resources.Load<Texture2D>("ActivitySheets/WorkStations/steam");
                if(texture) puff=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f),texture.width,0,SpriteMeshType.FullRect);
            }
            RefreshLayout();
        }
        public void RefreshLayout()
        {
            if(!root || !root.gameObject.activeSelf || !host || !host.sprite) return;
            var cell=host.sprite.rect.size;
            var area=host.rectTransform.rect;
            if(!layoutDirty && lastArea.Equals(area) && lastCell.Equals(cell)) return;
            layoutDirty=false;
            lastArea=area;
            lastCell=cell;
            float fit=Mathf.Min(area.width/cell.x,area.height/cell.y);
            root.sizeDelta=cell*fit;root.anchoredPosition=area.center;
            var size=root.sizeDelta;
            var cup=female ? new Vector2(.617f,.542f) : new Vector2(.625f,.52f);
            for(int i=0;i<steam.Length;i++)
            {
                int phase=(frame+i*2)%4;
                steam[i].sprite=puff;steam[i].enabled=puff;
                steam[i].color=new Color(1,1,1,opacity[phase]);
                steam[i].rectTransform.sizeDelta=new Vector2(size.x*.09f,size.y*.12f);
                steam[i].rectTransform.anchoredPosition=Vector2.Scale(cup-new Vector2(.5f,.5f),size)+new Vector2((i==0?-1:1)*size.x*.008f,size.y*(.04f+phase*.016f));
            }
            stream.color=new Color(.30f,.16f,.07f,frame==1 || frame==2 ? .9f : 0);
            stream.rectTransform.sizeDelta=new Vector2(Mathf.Max(1,size.x*.006f),size.y*.012f);
            stream.rectTransform.anchoredPosition=Vector2.Scale(cup-new Vector2(.5f,.5f),size)+new Vector2(0,size.y*.006f);
        }
    }
}
