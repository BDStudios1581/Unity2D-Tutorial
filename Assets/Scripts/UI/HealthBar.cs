using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private float _timetoDrain = 0.25f;
    [SerializeField] private Gradient _healthBarGradient;
    private Image _Image;
    private float _target = 1f;

    private Color _NewHealthBarColor;

    private Coroutine _drainHealthBarCoroutine;


    private void Awake()
    {
        _Image = GetComponent<Image>();

        //set the health bar color
        _Image.color = _healthBarGradient.Evaluate(_target);
    }

    public void UpdateHealthBar(float maxHeatlh,float currentHealth)
    {
        _target = currentHealth / maxHeatlh;

        _drainHealthBarCoroutine = StartCoroutine(DrainHealthBar());
        CheckeHealthBarGradientAmount();
    }
    private IEnumerator DrainHealthBar()
    {
        float fillAmount = _Image.fillAmount;
        Color currentColor = _Image.color;

        float elapsedTime = 0f;
        while (elapsedTime < _timetoDrain)
        {
            elapsedTime += Time.deltaTime;

            //lerp the fill amount
            _Image.fillAmount = Mathf.Lerp(fillAmount, _target, (elapsedTime / _timetoDrain));

            //lerp the color based on gradient
            _Image.color = Color.Lerp(currentColor, _NewHealthBarColor, (elapsedTime / _timetoDrain));

            yield return null;
        }
    }

    private void CheckeHealthBarGradientAmount()
    {
        _NewHealthBarColor = _healthBarGradient.Evaluate(_target);
    }
}