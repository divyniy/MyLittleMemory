using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

namespace Common.Text
{

    public class TextEngine
    {
        private Dictionary<char, AnimationTracker> marks = new Dictionary<char, AnimationTracker>();
        private AnimationTracker jiggleAnimationTrack = new AnimationTracker();

        private void SetupMarks()
        {
            marks = new Dictionary<char, AnimationTracker>()
            { 
                {'!', jiggleAnimationTrack}
            };
        }

        private TextMeshProUGUI mesh;
        private Vector3[][] baseVertices;

        public TextEngine(TextMeshProUGUI mesh)
        {
            SetupMarks();
            this.mesh = mesh;
        }

        public void SetPhrase(string text)
        {
            mesh.text = text;
            mesh.ForceMeshUpdate();
            GetVertices();
        }

        private void GetVertices()
        {
            TMP_TextInfo info = mesh.textInfo;
            baseVertices = new Vector3[info.meshInfo.Length][];

            for(int i = 0; i < info.meshInfo.Length; i++)
            {
                baseVertices[i] = (Vector3[]) info.meshInfo[i].vertices.Clone();
            }   
        }

        public List<string> Parse(string text)
        {
            int length = 1;
            int startindex = -1;

            List<string> result = new List<string>();

            if(text.IndexOf('<') == -1)
            {
                result.Add(text);
                return result; 
            }
            
            for(int i = 0; i < text.Length; i++)
            {
                if(text[i] == '<') 
                {
                    result.Add(text.Substring(startindex + 1, length - 1));

                    startindex = i; length = 0;
                }
                if(text[i] == '>') 
                {
                    if(length+1+startindex<text.Length)
                    {
                        result.Add(text.Substring(startindex, length + 1)); 
                    }

                    startindex = i; length = 0;
                }

                length++;
            }
            
            if(startindex < text.Length)
            {
                result.Add(text.Substring(startindex + 1));
            }


            return result;
        }

        /*
            RESULT - ЭТО ПАРСЕД ТЕКСТ
        */

        public IEnumerator PrintText(List<string> result, float typingSpeed) 
        {
            mesh.text = "";
            int characters = 0;

            for(int i = 0; i<result.Count; i++)
            {
                if(result[i] == "") continue;
                if(result[i][0] == '<')
                {
                    if(marks.ContainsKey(result[i][1]))
                    {
                        marks[result[i][1]].AddStart(characters);
                        continue;
                    }
                    if(marks.ContainsKey(result[i][2]))
                    {
                        marks[result[i][2]].AddEnd(characters);
                        continue;
                    }
                }

                characters+=result[i].Length;
            }

            for(int i = 0; i<result.Count; i++)
            {
                if(result[i] == "") continue;

                if(result[i][0] == '<')
                {
                    if(marks.ContainsKey(result[i][1])) continue;
                    if(marks.ContainsKey(result[i][2])) continue;

                    mesh.text += result[i];   

                    continue;
                }

                foreach(char f in result[i])
                {
                    mesh.text += f;
                    
                    yield return new WaitForSeconds(typingSpeed);
                }
            }

            GetVertices();
        }

        public void Update()
        {
            UpdateJiggle();
        }

        private void UpdateJiggle()
        {
            if(jiggleAnimationTrack.start.Count <= 0) return;
            mesh.ForceMeshUpdate();

            for(int i = 0; i < jiggleAnimationTrack.start.Count; i++)
            {
                if(jiggleAnimationTrack.start[i] >= 0 && jiggleAnimationTrack.start[i] < mesh.text.Length)
                {
                    int end = jiggleAnimationTrack.end.Count > i ? jiggleAnimationTrack.end[i]: -1;
                    Jiggle(mesh, jiggleAnimationTrack.start[i], end);
                }
                
            }
        }

        private void Jiggle(TextMeshProUGUI mesh, int startIndex, int endIndex = -1)
        {
            if (mesh.text.Length <= startIndex) return;
            if(endIndex > mesh.text.Length) return;

            if (endIndex != -1 && endIndex <= startIndex) return;

            if(endIndex == -1 || endIndex > mesh.text.Length)
            {
                endIndex = mesh.text.Length;
            }

            TMP_TextInfo textInfo = mesh.textInfo;
            

            if(baseVertices == null) return;

            for(int i = 0; i < endIndex - startIndex; i++)
            {
                TMP_CharacterInfo charInfo = textInfo.characterInfo[startIndex + i];
                if(!charInfo.isVisible) continue;

                int vertIndex = charInfo.vertexIndex;
                int materialIndex = charInfo.materialReferenceIndex;

                Vector3[] baseVerts = baseVertices[materialIndex];
                Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;

                Vector3 offset = new Vector3(Random.Range(-5, 6), Random.Range(-5, 6));

                vertices[vertIndex + 0] = baseVerts[vertIndex + 0] + offset;
                vertices[vertIndex + 1] = baseVerts[vertIndex + 1] + offset;
                vertices[vertIndex + 2] = baseVerts[vertIndex + 2] + offset;
                vertices[vertIndex + 3] = baseVerts[vertIndex + 3] + offset;
            }

            for(int i = 0; i< textInfo.meshInfo.Length; i++)
            {
                textInfo.meshInfo[i].mesh.vertices = textInfo.meshInfo[i].vertices;
            }

            mesh.UpdateVertexData();
        }

        public void ClearJiggle()
        {
            jiggleAnimationTrack = new AnimationTracker();
            SetupMarks();
        }
    }

    public class AnimationTracker
    {
        public List<int> start {get; private set;}
        public List<int> end {get; private set;}

        public AnimationTracker()
        {
            start = new List<int>();
            end = new List<int>();
        }

        public void AddStart(int rangeStart)
        {
            start.Add(rangeStart);
        }
        public void AddEnd(int rangeEnd)
        {
            end.Add(rangeEnd);
        }
    }
}

