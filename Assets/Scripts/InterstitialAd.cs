using System;
using DG.Tweening;
using Playgama;
using Playgama.Modules.Advertisement;
using UnityEngine;

/// <summary>
/// Показ межуровневой рекламы (interstitial) через Playgama Bridge.
/// Класс статический — переживает перезагрузку сцены.
/// Вызов: InterstitialAd.Show("placement", () => { ...что делать после рекламы... });
/// Колбэк вызывается ВСЕГДА: после закрытия рекламы, при ошибке,
/// если реклама не поддерживается или не открылась за отведённое время.
/// </summary>
public static class InterstitialAd
{
    // Сколько ждём, пока реклама откроется. Если за это время не открылась —
    // продолжаем игру, чтобы игрок не завис на чёрном экране.
    private const float OpenTimeoutSeconds = 8f;

    private static Action onFinished;
    private static bool isShowing;
    private static Tween timeoutTween;

    public static bool IsShowing => isShowing;

    public static void Show(string placement, Action onComplete)
    {
        if (isShowing)
        {
            return;
        }

        if (!Bridge.advertisement.isInterstitialSupported)
        {
            onComplete?.Invoke();
            return;
        }

        isShowing = true;
        onFinished = onComplete;

        Bridge.advertisement.interstitialStateChanged += OnInterstitialStateChanged;

        // ignoreTimeScale = true — таймер идёт даже при Time.timeScale = 0
        timeoutTween = DOVirtual.DelayedCall(OpenTimeoutSeconds, () =>
        {
            Debug.LogWarning("[Interstitial] Реклама не открылась вовремя, продолжаем игру");
            Finish();
        }, true);

        Bridge.advertisement.ShowInterstitial(placement);
    }

    private static void OnInterstitialStateChanged(InterstitialState state)
    {
        Debug.Log($"[Interstitial] state = {state}");

        switch (state)
        {
            case InterstitialState.Opened:
                // Реклама открылась — таймаут больше не нужен, ставим игру на паузу
                timeoutTween?.Kill();
                timeoutTween = null;
                SetGamePaused(true);
                break;

            case InterstitialState.Closed:
            case InterstitialState.Failed:
                Finish();
                break;

            // Loading и прочие состояния — просто ждём
            default:
                break;
        }
    }

    private static void Finish()
    {
        if (!isShowing)
        {
            return;
        }

        isShowing = false;

        timeoutTween?.Kill();
        timeoutTween = null;

        Bridge.advertisement.interstitialStateChanged -= OnInterstitialStateChanged;
        SetGamePaused(false);

        Action callback = onFinished;
        onFinished = null;
        callback?.Invoke();
    }

    private static void SetGamePaused(bool paused)
    {
        // AudioListener.pause не конфликтует с AudioListener.volume,
        // которым управляет PlatformStateController
        AudioListener.pause = paused;

        if (paused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            // Возвращаем время с учётом паузы от платформы
            bool platformPaused = PlatformStateController.Instance != null
                                  && PlatformStateController.Instance.IsPaused;
            Time.timeScale = platformPaused ? 0f : 1f;
        }
    }
}