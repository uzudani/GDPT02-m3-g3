using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EndGame : MonoBehaviour
{
    private bool _isEntered;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hero"))
        {
            if (_isEntered == false)
            //SE il gameObject non e'ancora entrato
            {
                Debug.Log($"Livello completato!");
                //gameObject.SetActive(false); //Disattivo una volta effettuato il trigger
                _isEntered = true;
            }
        }
    }
}
//COMMENTO: Ho lavorato con un doppio if perche' la condizione di "riempimento variabile" avviene nel momento
// in cui il mio gameObject con il tag assegnato effettua un trigger con il gameObject deelo script
// Una volta che cio' avviene, dico al sistema di non stampare piu il messaggio perche' adesso la mia variabile
// e' piena (true) quindi tornanto ad effettuare il trigger non avviene piu la stampa poiche la variabile non e' piu false ma true
