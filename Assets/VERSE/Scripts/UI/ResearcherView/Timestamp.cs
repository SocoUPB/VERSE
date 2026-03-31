using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace VERSE
{
    public class Timestamp : MonoBehaviour
    {
        public TMP_Text text;

        void Update()
        {
            text.text = DateTime.Now.ToString(Constants.TIMESTAMP_FORMAT_WITH_MS);
        }
    }
}
