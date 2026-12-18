using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public sealed class PixelIcons : MonoBehaviour
    {
        public string resourceKey;
        Image image;
        static readonly Dictionary<string,Sprite> cache = new Dictionary<string,Sprite>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCache() => cache.Clear();

        static Sprite Load(string key)
        {
            if (cache.TryGetValue(key,out var sprite) && sprite && sprite.texture) return sprite;
            var texture=Resources.Load<Texture2D>("PixelIcons/"+key);
            if (!texture) return null;
            texture.filterMode=FilterMode.Point;
            sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect);
            sprite.name="Icon_"+key;cache[key]=sprite;return sprite;
        }
        void OnEnable() => Refresh();
        void LateUpdate() { if(image && (!image.sprite || !image.sprite.texture)) Refresh(); }
        public void Refresh()
        {
            if (string.IsNullOrEmpty(resourceKey)) return;
            if (!image) image=GetComponent<Image>();
            if (!Application.isPlaying && image.sprite && image.sprite.texture && image.sprite.texture.name==resourceKey) { image.enabled=true; return; }
            image.sprite=Load(resourceKey);image.enabled=image.sprite;
        }
        public static Image Add(Transform parent,string key,float size)
        {
            var root=UIKit.Rect("Icon_"+key,parent);
            var image=root.gameObject.AddComponent<Image>();image.preserveAspect=true;image.raycastTarget=false;
            UIKit.LE(root,size,size,size,size,0);
            var icon=root.gameObject.AddComponent<PixelIcons>();icon.resourceKey=key;icon.Refresh();return image;
        }
        public static void Decorate(Button button,string key)
        {
            var refs=button.GetComponent<WidgetRefs>();
            var row=UIKit.Rect("IconLabel",button.transform);
            row.anchorMin=row.anchorMax=new Vector2(.5f,.5f);row.pivot=new Vector2(.5f,.5f);
            row.gameObject.AddComponent<LayoutElement>().ignoreLayout=true;
            UIKit.HStack(row,8,0,TextAnchor.MiddleCenter);
            var fit=row.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit=ContentSizeFitter.FitMode.PreferredSize;fit.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
            Add(row,key,40);
            refs.label.transform.SetParent(row,false);
            refs.label.textWrappingMode=TMPro.TextWrappingModes.NoWrap;
        }
    }
}
