using System.ComponentModel;
using System.Threading.Tasks;
using System.Threading;
using Android.Content;
using Android.Runtime;
using AndroidX.AppCompat.Widget;
using Com.Airbnb.Lottie;

using Lottie.Maui;
using Lottie.Maui.Platforms.Android;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls.Compatibility.Platform.Android;
using Microsoft.Maui.Controls.Platform;
using Microsoft.Maui.Handlers;
using System;

namespace Lottie.Maui.Platforms.Android
{
#pragma warning disable 0618
    public class AnimationViewRenderer : ViewHandler<AnimationView, LottieAnimationView>
    {
        private AnimatorListener _animatorListener;
        private AnimatorUpdateListener _animatorUpdateListener;
        private LottieOnCompositionLoadedListener _lottieOnCompositionLoadedListener;
        private LottieFailureListener _lottieFailureListener;
        private ClickListener _clickListener;

        protected override LottieAnimationView CreatePlatformView()
        {            
            _animatorListener = new AnimatorListener
            {
                OnAnimationCancelImpl = () => VirtualView.InvokeStopAnimation(),
                OnAnimationEndImpl = () => VirtualView.InvokeFinishedAnimation(),
                OnAnimationPauseImpl = () => VirtualView.InvokePauseAnimation(),
                OnAnimationRepeatImpl = () => VirtualView.InvokeRepeatAnimation(),
                OnAnimationResumeImpl = () => VirtualView.InvokeResumeAnimation(),
                OnAnimationStartImpl = () => VirtualView.InvokePlayAnimation()
            };
            return new LottieAnimationView(Context);
        } 
        #region ProprtyMapper
        public static PropertyMapper<AnimationView, AnimationViewRenderer> PropertyMapper = new PropertyMapper<AnimationView, AnimationViewRenderer>(ViewHandler.ViewMapper)
        {
            [nameof(AnimationView.Frame)] = MapFrame,
            [nameof(AnimationView.Progress)] = MapProgress,
            [nameof(AnimationView.Speed)] = MapSpeed,
            [nameof(AnimationView.MinFrame)] = MapMinFrame,
            [nameof(AnimationView.MaxFrame)] = MapMaxFrame,
            [nameof(AnimationView.MinProgress)] = MapMinProgress,
            [nameof(AnimationView.MaxProgress)] = MapMaxProgress,
            [nameof(AnimationView.RepeatCount)] = MapRepeatCount,
            [nameof(AnimationView.RepeatMode)] = MapRepeatMode,
            [nameof(AnimationView.ImageAssetsFolder)] = MapImageAssetsFolder,
            [nameof(AnimationView.Frame)] = MapFrame,
            [nameof(AnimationView.Progress)] = MapProgress,
            [nameof(AnimationView.IsAnimating)] = MapIsAnimating,
            [nameof(AnimationView.Duration)] = MapDuration,
            [nameof(AnimationView.Scale)] = MapsScale,
            [nameof(AnimationView.AutoPlay)] = MapsAutoPlay,
            [nameof(AnimationView.EnableMergePathsForKitKatAndAbove)] = MapEnableMergePathsForKitKatAndAbove,
        };

        private static void MapsAutoPlay(AnimationViewRenderer renderer, AnimationView view)
        {
        }

        private static void MapEnableMergePathsForKitKatAndAbove(AnimationViewRenderer renderer, AnimationView view)
        {
            renderer.PlatformView.EnableMergePathsForKitKatAndAbove(view.EnableMergePathsForKitKatAndAbove);
        }
        private static void MapsScale(AnimationViewRenderer renderer, AnimationView view)
        {
            renderer.PlatformView.Scale = Convert.ToSingle(view.Scale);
        }

        private static void MapImageAssetsFolder(AnimationViewRenderer renderer, AnimationView view)
        {
            if (!string.IsNullOrEmpty(view.ImageAssetsFolder))
                renderer.PlatformView.ImageAssetsFolder = view.ImageAssetsFolder;



        }

        private static void MapDuration(AnimationViewRenderer renderer, AnimationView view)
        {
            view.Duration = renderer.PlatformView.Duration;
        }

        private static void MapIsAnimating(AnimationViewRenderer renderer, AnimationView view)
        {
            view.IsAnimating = renderer.PlatformView.IsAnimating;

            //SetNativeControl(_animationView);

            if (view.AutoPlay || view.IsAnimating)
                renderer.PlatformView.PlayAnimation();
        }

        private static void MapRepeatMode(AnimationViewRenderer renderer, AnimationView view)
        {
            renderer.PlatformView.RepeatMode = (int) view.RepeatMode;
            renderer.PlatformView.ConfigureRepeat(view.RepeatMode, view.RepeatCount);

        }

        private static void MapRepeatCount(AnimationViewRenderer renderer, AnimationView view)
        {
            renderer.PlatformView.RepeatCount = view.RepeatCount;
            renderer.PlatformView.ConfigureRepeat(view.RepeatMode, view.RepeatCount);

        }

        private static void MapMaxProgress(AnimationViewRenderer renderer, AnimationView view)
        {
            if (view.MaxProgress != float.MinValue)
                renderer.PlatformView.SetMaxProgress(view.MaxProgress);
        }

        private static void MapMinProgress(AnimationViewRenderer renderer, AnimationView view)
        {
            if (view.MinProgress != float.MinValue)
                renderer.PlatformView.SetMinProgress(view.MinProgress);
        }

        private static void MapMaxFrame(AnimationViewRenderer renderer, AnimationView view)
        {
            if (view.MaxFrame != int.MinValue)
                renderer.PlatformView.SetMaxFrame(view.MaxFrame);
        }

        private static void MapMinFrame(AnimationViewRenderer renderer, AnimationView view)
        {
            if (view.MinFrame != int.MinValue)
                renderer.PlatformView.SetMinFrame(view.MinFrame);
        }

        private static void MapSpeed(AnimationViewRenderer renderer, AnimationView view)
        {
            view.Speed = renderer.PlatformView.Speed;
        }

        private static void MapProgress(AnimationViewRenderer renderer, AnimationView view)
        {
            view.Progress = renderer.PlatformView.Progress;
        }

        private static void MapFrame(AnimationViewRenderer renderer, AnimationView view)
        {
            view.Frame = renderer.PlatformView.Frame;
        }
        #endregion
        #region CommandMapper
        public static CommandMapper<AnimationView, AnimationViewRenderer> CommandMapper = new(ViewCommandMapper)
        {
            [nameof(AnimationView.PlayAnimation)] = MapPlayCommand,
            [nameof(AnimationView.StopAnimation)] = MapStopCommand,
            [nameof(AnimationView.PauseAnimation)] = MapPauseCommand,
            [nameof(AnimationView.Click)] = MapClickCommand,
            [nameof(AnimationView.ResumeAnimation)] = MapResumeCommand,
            [nameof(AnimationView.PlayMinAndMaxFrame)] = MapPlayMinAndMaxFrameCommand,
            [nameof(AnimationView.PlayMinAndMaxProgress)] = MapPlayMinAndMaxProgressCommand,
            [nameof(AnimationView.ReverseAnimationSpeed)] = MapReverseAnimationSpeedCommand,
        };

        private static void MapReverseAnimationSpeedCommand(AnimationViewRenderer renderer, AnimationView view, object arg3)
        {
            renderer.PlatformView.ReverseAnimationSpeed();
        }

        private static void MapPlayMinAndMaxProgressCommand(AnimationViewRenderer renderer, AnimationView view, object arg3)
        {
            if (arg3 is (float minProgress, float maxProgress))
            {
                renderer.PlatformView.SetMinAndMaxProgress(minProgress, maxProgress);
                renderer.PlatformView.PlayAnimation();
            }
        }

        private static void MapPlayMinAndMaxFrameCommand(AnimationViewRenderer renderer, AnimationView view, object arg3)
        {
            if (arg3 is (int minFrame, int maxFrame))
            {
                renderer.PlatformView.SetMinAndMaxFrame(minFrame, maxFrame);
                renderer.PlatformView.PlayAnimation();
            }
        }

        private static void MapResumeCommand(AnimationViewRenderer renderer, AnimationView view, object arg3)
        {
            renderer.PlatformView.ResumeAnimation();
        }

        private static void MapClickCommand(AnimationViewRenderer renderer, AnimationView view, object arg3)
        {
            renderer.PlatformView.PerformClick();
        }

        private static void MapPauseCommand(AnimationViewRenderer renderer, AnimationView view, object arg3)
        {
            renderer.PlatformView.PauseAnimation();
        }

        private static void MapStopCommand(AnimationViewRenderer renderer, AnimationView view, object arg3)
        {
            renderer.PlatformView.CancelAnimation();
            renderer.PlatformView.Progress = 0.0f; 
        }

        private static void MapPlayCommand(AnimationViewRenderer renderer, AnimationView view, object arg3)
        {
            renderer.PlatformView.PlayAnimation();
        }
        #endregion
        public AnimationViewRenderer() : base(PropertyMapper, CommandMapper)
        {
        }

        protected override void DisconnectHandler(LottieAnimationView platformView)
        {
            base.DisconnectHandler(platformView);
            if (platformView == null)
                return;


            platformView.RemoveAnimatorListener(_animatorListener);
            platformView.RemoveAllUpdateListeners();
            platformView.RemoveLottieOnCompositionLoadedListener(_lottieOnCompositionLoadedListener);
            platformView.SetFailureListener(null);
            platformView.SetOnClickListener(null);

        }
        protected async override void ConnectHandler(LottieAnimationView platformView)
        {
            base.ConnectHandler(platformView);

            if (platformView == null)
                return;

            _animatorUpdateListener = new AnimatorUpdateListener
            {
                OnAnimationUpdateImpl = (progress) => VirtualView.InvokeAnimationUpdate(progress)
            };
            _lottieOnCompositionLoadedListener = new LottieOnCompositionLoadedListener
            {
                OnCompositionLoadedImpl = (composition) => VirtualView.InvokeAnimationLoaded(composition)
            };
            _lottieFailureListener = new LottieFailureListener
            {
                OnResultImpl = (exception) => VirtualView.InvokeFailure(exception)
            };
            _clickListener = new ClickListener
            {
                OnClickImpl = () => VirtualView.InvokeClick()
            };

            platformView.AddAnimatorListener(_animatorListener);
            platformView.AddAnimatorUpdateListener(_animatorUpdateListener);
            platformView.AddLottieOnCompositionLoadedListener(_lottieOnCompositionLoadedListener);
            platformView.SetFailureListener(_lottieFailureListener);
            platformView.SetOnClickListener(_clickListener);


            platformView.TrySetAnimation(VirtualView);

            platformView.SetCacheComposition(VirtualView.CacheComposition);
            //_animationView.SetFallbackResource(e.NewElement.FallbackResource.);
            //_animationView.Composition = e.NewElement.Composition;




            platformView.ConfigureRepeat(VirtualView.RepeatMode, VirtualView.RepeatCount);




            if (VirtualView.AutoPlay || VirtualView.IsAnimating)
                platformView.PlayAnimation();
        }        
    }
#pragma warning restore 0618
}
