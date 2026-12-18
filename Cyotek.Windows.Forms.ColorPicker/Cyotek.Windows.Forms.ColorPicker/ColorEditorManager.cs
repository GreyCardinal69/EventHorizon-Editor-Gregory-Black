using System;
using System.ComponentModel;
using System.Drawing;

namespace Cyotek.Windows.Forms
{
    // Cyotek Color Picker controls library
    // Copyright © 2013-2015 Cyotek Ltd.
    // http://cyotek.com/blog/tag/colorpicker

    // Licensed under the MIT License. See license.txt for the full text.

    // If you use this code in your applications, donations or attribution are welcome

    /// <summary>
    /// Represents a control that binds multiple editors together as a single composite unit.
    /// </summary>
    [DefaultEvent("ColorChanged")]
    public class ColorEditorManager : Component, IColorEditor
    {
        #region Constants

        private static readonly object _eventColorChanged = new object();

        private static readonly object _eventColorEditorChanged = new object();

        private static readonly object _eventColorGridChanged = new object();

        private static readonly object _eventColorWheelChanged = new object();

        private static readonly object _eventLightnessColorSliderChanged = new object();

        private static readonly object _eventScreenColorPickerChanged = new object();

        #endregion

        #region Fields

        private Color _color;

        private ColorEditor _colorEditor;

        private ColorGrid _grid;

        private HslColor _hslColor;

        private LightnessColorSlider _lightnessColorSlider;

        private ScreenColorPicker _screenColorPicker;

        private ColorWheel _wheel;

        #endregion

        #region Events

        [Category("Property Changed")]
        public event EventHandler ColorEditorChanged
        {
            add { Events.AddHandler(_eventColorEditorChanged, value); }
            remove { Events.RemoveHandler(_eventColorEditorChanged, value); }
        }

        [Category("Property Changed")]
        public event EventHandler ColorGridChanged
        {
            add { Events.AddHandler(_eventColorGridChanged, value); }
            remove { Events.RemoveHandler(_eventColorGridChanged, value); }
        }

        [Category("Property Changed")]
        public event EventHandler ColorWheelChanged
        {
            add { Events.AddHandler(_eventColorWheelChanged, value); }
            remove { Events.RemoveHandler(_eventColorWheelChanged, value); }
        }

        [Category("Property Changed")]
        public event EventHandler LightnessColorSliderChanged
        {
            add { Events.AddHandler(_eventLightnessColorSliderChanged, value); }
            remove { Events.RemoveHandler(_eventLightnessColorSliderChanged, value); }
        }

        [Category("Property Changed")]
        public event EventHandler ScreenColorPickerChanged
        {
            add { Events.AddHandler(_eventScreenColorPickerChanged, value); }
            remove { Events.RemoveHandler(_eventScreenColorPickerChanged, value); }
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the linked <see cref="ColorEditor"/>.
        /// </summary>
        [Category("Behavior")]
        [DefaultValue(typeof(ColorEditor), null)]
        public virtual ColorEditor ColorEditor
        {
            get { return _colorEditor; }
            set
            {
                if (ColorEditor != value)
                {
                    _colorEditor = value;

                    OnColorEditorChanged(EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Gets or sets the linked <see cref="ColorGrid"/>.
        /// </summary>
        [Category("Behavior")]
        [DefaultValue(typeof(ColorGrid), null)]
        public virtual ColorGrid ColorGrid
        {
            get { return _grid; }
            set
            {
                if (ColorGrid != value)
                {
                    _grid = value;

                    OnColorGridChanged(EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Gets or sets the linked <see cref="ColorWheel"/>.
        /// </summary>
        [Category("Behavior")]
        [DefaultValue(typeof(ColorWheel), null)]
        public virtual ColorWheel ColorWheel
        {
            get { return _wheel; }
            set
            {
                if (ColorWheel != value)
                {
                    _wheel = value;

                    OnColorWheelChanged(EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Gets or sets the component color as a HSL structure.
        /// </summary>
        /// <value>The component color.</value>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual HslColor HslColor
        {
            get { return _hslColor; }
            set
            {
                if (HslColor != value)
                {
                    _hslColor = value;
                    _color = value.ToRgbColor();

                    OnColorChanged(EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Gets or sets the linked <see cref="LightnessColorSlider"/>.
        /// </summary>
        [Category("Behavior")]
        [DefaultValue(typeof(LightnessColorSlider), null)]
        public virtual LightnessColorSlider LightnessColorSlider
        {
            get { return _lightnessColorSlider; }
            set
            {
                if (LightnessColorSlider != value)
                {
                    _lightnessColorSlider = value;

                    OnLightnessColorSliderChanged(EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Gets or sets the linked <see cref="ScreenColorPicker"/>.
        /// </summary>
        [Category("Behavior")]
        [DefaultValue(typeof(ScreenColorPicker), null)]
        public virtual ScreenColorPicker ScreenColorPicker
        {
            get { return _screenColorPicker; }
            set
            {
                if (ScreenColorPicker != value)
                {
                    _screenColorPicker = value;

                    OnScreenColorPickerChanged(EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether updating of linked components is disabled.
        /// </summary>
        /// <value><c>true</c> if updated of linked components is disabled; otherwise, <c>false</c>.</value>
        protected bool LockUpdates { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Binds events for the specified editor.
        /// </summary>
        /// <param name="control">The <see cref="IColorEditor"/> to bind to.</param>
        protected virtual void BindEvents(IColorEditor control)
        {
            control.ColorChanged += ColorChangedHandler;
        }

        /// <summary>
        /// Raises the <see cref="ColorChanged" /> event.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected virtual void OnColorChanged(EventArgs e)
        {
            EventHandler handler;

            Synchronize(this);

            handler = (EventHandler)Events[_eventColorChanged];

            handler?.Invoke(this, e);
        }

        /// <summary>
        /// Raises the <see cref="ColorEditorChanged" /> event.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected virtual void OnColorEditorChanged(EventArgs e)
        {
            EventHandler handler;

            if (ColorEditor != null)
            {
                BindEvents(ColorEditor);
            }

            handler = (EventHandler)Events[_eventColorEditorChanged];

            handler?.Invoke(this, e);
        }

        /// <summary>
        /// Raises the <see cref="ColorGridChanged" /> event.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected virtual void OnColorGridChanged(EventArgs e)
        {
            EventHandler handler;

            if (ColorGrid != null)
            {
                BindEvents(ColorGrid);
            }

            handler = (EventHandler)Events[_eventColorGridChanged];

            handler?.Invoke(this, e);
        }

        /// <summary>
        /// Raises the <see cref="ColorWheelChanged" /> event.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected virtual void OnColorWheelChanged(EventArgs e)
        {
            EventHandler handler;

            if (ColorWheel != null)
            {
                BindEvents(ColorWheel);
            }

            handler = (EventHandler)Events[_eventColorWheelChanged];

            handler?.Invoke(this, e);
        }

        /// <summary>
        /// Raises the <see cref="LightnessColorSliderChanged" /> event.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected virtual void OnLightnessColorSliderChanged(EventArgs e)
        {
            EventHandler handler;

            if (LightnessColorSlider != null)
            {
                BindEvents(LightnessColorSlider);
            }

            handler = (EventHandler)Events[_eventLightnessColorSliderChanged];

            handler?.Invoke(this, e);
        }

        /// <summary>
        /// Raises the <see cref="ScreenColorPickerChanged" /> event.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected virtual void OnScreenColorPickerChanged(EventArgs e)
        {
            EventHandler handler;

            if (ScreenColorPicker != null)
            {
                BindEvents(ScreenColorPicker);
            }

            handler = (EventHandler)Events[_eventScreenColorPickerChanged];

            handler?.Invoke(this, e);
        }

        /// <summary>
        /// Sets the color of the given editor.
        /// </summary>
        /// <param name="control">The <see cref="IColorEditor"/> to update.</param>
        /// <param name="sender">The <see cref="IColorEditor"/> triggering the update.</param>
        protected virtual void SetColor(IColorEditor control, IColorEditor sender)
        {
            if (control != null && control != sender)
            {
                control.Color = sender.Color;
            }
        }

        /// <summary>
        /// Synchronizes linked components with the specified <see cref="IColorEditor"/>.
        /// </summary>
        /// <param name="sender">The <see cref="IColorEditor"/> triggering the update.</param>
        protected virtual void Synchronize(IColorEditor sender)
        {
            if (!LockUpdates)
            {
                try
                {
                    LockUpdates = true;
                    SetColor(ColorGrid, sender);
                    SetColor(ColorWheel, sender);
                    SetColor(ScreenColorPicker, sender);
                    SetColor(ColorEditor, sender);
                    SetColor(LightnessColorSlider, sender);
                }
                finally
                {
                    LockUpdates = false;
                }
            }
        }

        /// <summary>
        /// Handler for linked controls.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ColorChangedHandler(object sender, EventArgs e)
        {
            if (!LockUpdates)
            {
                IColorEditor source;

                source = (IColorEditor)sender;

                LockUpdates = true;
                Color = source.Color;
                LockUpdates = false;
                Synchronize(source);
            }
        }

        #endregion

        #region IColorEditor Interface

        [Category("Property Changed")]
        public event EventHandler ColorChanged
        {
            add { Events.AddHandler(_eventColorChanged, value); }
            remove { Events.RemoveHandler(_eventColorChanged, value); }
        }

        /// <summary>
        /// Gets or sets the component color.
        /// </summary>
        /// <value>The component color.</value>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual Color Color
        {
            get { return _color; }
            set
            {
                if (_color != value)
                {
                    _color = value;
                    _hslColor = new HslColor(value);

                    OnColorChanged(EventArgs.Empty);
                }
            }
        }

        #endregion
    }
}
