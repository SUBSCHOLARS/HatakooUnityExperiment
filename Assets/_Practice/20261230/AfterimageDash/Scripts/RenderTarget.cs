using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace Hatakoo.Practice.AfterimageDash
{
    public class RenderTarget : MonoBehaviour
    {
        // 描画したいレンダーテクスチャリスト
        [SerializeField]
        private RenderTexture[] writeTexList;

        // 残像を描画するイメージリスト
        [SerializeField]
        private RawImage[] imageList;

        [SerializeField]
        private float waitInterval;

        [SerializeField]
        private PlayerMove playerMove;

        // フレームカウント
        int count = 0;

        private float waitIntervalCount;

        Camera ownedCamera;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            ownedCamera = GetComponent<Camera>();
        }

        // Update is called once per frame
        void Update()
        {
            if(!playerMove.IsDash)
            {
                foreach(RenderTexture renderTexture in writeTexList)
                {
                    // GL.ClearによってRenderTextureの内容をクリアする。
                    // GL.Clearは低レベルのAPIのため、引数い特定のRenderTextureを渡すことができない。
                    // よって現在アクティブになっているRenderTextureをRenderTexture.activeで明示的に切り替えて使う
                    var prev = RenderTexture.active;
                    RenderTexture.active = renderTexture;
                    GL.Clear(clearDepth: true, clearColor: true, Color.clear);
                    RenderTexture.active = prev;
                }
                return;
            }
            waitIntervalCount += Time.deltaTime;
            if(waitIntervalCount >= waitInterval)
            {
                count++;
                // レンダーテクスチャリストの内の一枚を最新の描画にセットする
                ownedCamera.targetTexture = writeTexList[count % writeTexList.Length];
                // 残像を描画するイメージリストを順番に入れ替えていく
                for (int i = 0; i < imageList.Length; i++)
                {
                    int cal = (count % writeTexList.Length + i) % imageList.Length;
                    imageList[i].texture = writeTexList[cal];
                }
                waitIntervalCount = 0f;
                if(count % writeTexList.Length == 0)
                {
                    playerMove.SetIsDash(false);
                }
            }
        }
    }
}
