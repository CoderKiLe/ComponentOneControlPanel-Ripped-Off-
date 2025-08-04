using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Navigation;
using C1.Tools.ComponentOneControlPanel.Containers;
using Microsoft.Win32;
using Newtonsoft.Json.Linq;
using Media = System.Windows.Media;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    /// <summary>
    /// changes the background of the close sign in close button
    /// on hover
    /// </summary>
    public class CloseButtonForeGroundConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var geoMetry = Geometry.Parse(
                "M0.7,24C0.4,24 0.2,23.9 0,23.6 -0.1,23.3 0,23 0.2,22.8 0.3,22.7 0.3,22.7 0.4,22.6 3.8,19.2 7.3,15.7 10.7,12.3 11,12 11,12 10.7,11.8 7.2,8.3 3.7,4.8 0.3,1.3 0,1 -0.1,0.7 0.1,0.4 0.2,0.1 0.6,0 0.9,0 1.1,0 1.2,0.2 1.4,0.3 4.3,3.2 7.2,6.1 10.2,9.1 10.8,9.7 11.3,10.2 11.9,10.8 12.1,11 12.1,11 12.3,10.8 15.7,7.3 19.2,3.9 22.6,0.4 22.7,0.3 22.8,0.2 22.8,0.2 23.1,3.33066907387547E-16 23.5,3.33066907387547E-16 23.8,0.2 24.1,0.5 24.1,0.9 23.9,1.2 23.8,1.3 23.8,1.4 23.7,1.4 20.3,4.9 16.8,8.3 13.4,11.7 13.2,11.9 13.2,12 13.4,12.1 16.9,15.6 20.3,19 23.8,22.5 24,22.7 24.2,23 24.1,23.3 24,23.6 23.9,23.8 23.6,23.9 23.3,24 23,23.9 22.8,23.7 21.5,22.4 20.2,21.1 18.9,19.8 16.7,17.6 14.5,15.4 12.3,13.2 12.1,13 12.1,13 11.9,13.2 8.40000000000001,16.7 5.00000000000001,20.2 1.50000000000001,23.6 1.2,23.8 1,24 0.7,24z"
            );
            try
            {
                if (value.ToString() == "1")
                    return new GeometryDrawing(
                        new SolidColorBrush(
                            (Media.Color)Media.ColorConverter.ConvertFromString("#FFFFFF")
                        ),
                        null,
                        geoMetry
                    );
            }
            catch { }
            return new GeometryDrawing(
                new SolidColorBrush((Media.Color)Media.ColorConverter.ConvertFromString("#000000")),
                null,
                geoMetry
            );
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the style of the edition tile
    /// </summary>
    public class EditionTileEnabledConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((bool)value)
                    return App.Current.Resources["CustomizedC1TileFullVersionStyle"] as Style;
            }
            catch { }
            return App.Current.Resources["CustomizedC1TileDisabledFullVersionStyle"] as Style;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// enables/ disables the close button
    /// </summary>
    public class SettingsButtonEnabledConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (!(bool)value)
                    return App.Current.Resources["settingsBtnDisabledStyle"] as Style;
            }
            catch { }
            return App.Current.Resources["settingsBtnStyle"] as Style;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the visibility of the help link in an app
    /// </summary>
    public class AppHelpLinkVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (!string.IsNullOrEmpty(value.ToString()))
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Collapsed;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the text of the header in the install/uninstall
    /// progress panel
    /// </summary>
    public class InUnInstallHeaderTextConvertor : IMultiValueConverter
    {
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                var completed = (bool)values[0];
                var allAborted = (bool)values[1];
                if (completed)
                    return allAborted
                        ? App.Current.Resources["InUninstlActionAbortedTxt"].ToString()
                        : App.Current.Resources["InUninstlActionCompletedTxt"].ToString();
            }
            catch { }
            return App.Current.Resources["InUninstlActionHeadrTxt"].ToString();
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// visibility of the user button
    /// </summary>
    public class LoggedInButtonVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (!string.IsNullOrEmpty(value.ToString()))
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Collapsed;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// visibility of the settings button
    /// </summary>
    public class SettingsChangeButtonVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var rtStr = RegistryOps.CheckIf64()
                    ? @"SOFTWARE\Wow6432Node\ComponentOne"
                    : @"SOFTWARE\ComponentOne";
                var reg = Registry.LocalMachine.OpenSubKey(rtStr, true);
                if (reg != null)
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Collapsed;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the style of the change button
    /// in the settings
    /// </summary>
    public class SettingsChangeButtonStyleConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((bool)value)
                    return App.Current.Resources["secondaryButtonDisabledStyle"] as Style;
            }
            catch { }
            return App.Current.Resources["secondaryButtonStyle"] as Style;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the style of the TextBox to enter settings
    /// to enabled or disabled
    /// </summary>
    public class SettingsTextBoxStyleConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((bool)value)
                    return App.Current.Resources["dataTxtBoxdisabledStyle"] as Style;
            }
            catch { }
            return App.Current.Resources["dataTxtBoxStyle"] as Style;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets style of the register button
    /// in the login screen
    /// </summary>
    public class RegisterButtonStyleConvertor : IMultiValueConverter
    {
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                if (
                    !string.IsNullOrEmpty(values[0].ToString())
                    && !string.IsNullOrEmpty(values[1].ToString())
                    && !string.IsNullOrEmpty(values[2].ToString())
                    && !string.IsNullOrEmpty(values[3].ToString())
                    && !string.IsNullOrEmpty(values[4].ToString())
                    && !string.IsNullOrEmpty(values[5].ToString())
                )
                    return App.Current.Resources["licenseActivateBtnStyle"] as Style;
            }
            catch { }
            return App.Current.Resources["licenseActivateBtndisabledStyle"] as Style;
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    public class LoginRegistrationVisibilityConvertor : IValueConverter
    {
        /// <summary>
        /// determines whether to display Login/Register options
        /// in the Login screen
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var param = parameter.ToString();
                var selectedFeature = value.ToString();
                if (param == selectedFeature)
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Collapsed;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets style of the login button
    /// </summary>
    public class LoginButtonStyleConvertor : IMultiValueConverter
    {
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                if (
                    !string.IsNullOrEmpty(values[0].ToString())
                    && !string.IsNullOrEmpty(values[1].ToString())
                )
                    return App.Current.Resources["licenseActivateBtnStyle"] as Style;
            }
            catch { }
            return App.Current.Resources["licenseActivateBtndisabledStyle"] as Style;
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// changes the text of the button in the apps section
    /// to download or open
    /// </summary>
    public class AppOperationFunctionTextConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((bool)value)
                    return App.Current.Resources["openStr"].ToString();
            }
            catch { }
            return App.Current.Resources["dnloadStr"].ToString();
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// determines whether the update button
    /// should be enabled or not
    /// </summary>
    public class C1LiveLaunchUpdateStyleConvertor : IMultiValueConverter
    {
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                var installedVersion = values[0].ToString();
                if (installedVersion == App.Current.Resources["livenIStr"].ToString())
                    throw new Exception();
                var selectedVersion = values[1].ToString();
                if (installedVersion != selectedVersion)
                    return App.Current.Resources["C1LiveOptionsBtnStyle"] as Style;
            }
            catch { }
            return App.Current.Resources["C1LiveOptionsDisabledBtnStyle"] as Style;
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets visibility of
    /// changelog and readme in C1Live
    /// </summary>
    public class C1LiveLaunchOptionsVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter == null)
            {
                if (value == null)
                    return App.Current.Resources["C1LiveOptionsDisabledBtnStyle"] as Style;
            }
            else
            {
                if (parameter.ToString() == "update" && !(bool)value)
                    return App.Current.Resources["C1LiveOptionsDisabledBtnStyle"] as Style;
            }
            return App.Current.Resources["C1LiveOptionsBtnStyle"] as Style;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the text to
    /// display hotfix or not
    /// </summary>
    public class C1LiveHotFixTextVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value.ToString() == "0")
                return Visibility.Collapsed;
            return Visibility.Visible;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// determines update text in
    /// Update ->Latest Licensed Version
    /// </summary>
    public class C1LiveUpdateLatestLicenseTextConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var availableUpdateString = value.ToString();
                if (availableUpdateString != App.Current.Resources["livenIStr"].ToString())
                {
                    return App.Current.Resources["liveUpdtLatestLicnStr"].ToString();
                }
            }
            catch { }
            return App.Current.Resources["liveUpdtLatestLicn1Str"].ToString();
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// determines update text in Update
    /// </summary>
    public class C1LiveUpdateLatestTextConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var availableUpdateString = value.ToString();
                if (availableUpdateString != App.Current.Resources["livenIStr"].ToString())
                {
                    return App.Current.Resources["liveUpdtLatestStr"].ToString();
                }
            }
            catch { }
            return App.Current.Resources["liveUpdtLatest1Str"].ToString();
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the text of the download/update button in the
    /// build repository section
    /// </summary>
    public class C1LiveUpdateButtonTextConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var availableUpdateString = value.ToString();
                if (availableUpdateString != App.Current.Resources["livenIStr"].ToString())
                {
                    return App.Current.Resources["updtStr"].ToString();
                }
            }
            catch { }
            return App.Current.Resources["dnloadStr"].ToString();
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// <summary>
    /// sets the visibility of the latest news section
    /// in the fullversion window
    /// </summary>
    public class LatestNewsVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var selectedActionName = (string)value;
                if (selectedActionName == "Builds")
                    return Visibility.Collapsed;
                if (selectedActionName == "AppsAndTools")
                    return Visibility.Collapsed;
            }
            catch { }
            return Visibility.Visible;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the display of the green banner on the full version page
    /// </summary>
    public class FullVersionBannerVisiblityConvertor : IMultiValueConverter
    {
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                var isSpinning = (bool)values[0];
                if (isSpinning)
                    return Visibility.Hidden;
                var firstTimeViewed = (bool)values[1];
                if (firstTimeViewed)
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Hidden;
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// determines the visibility of the back button
    /// in the full version page
    /// </summary>
    public class BackButtonVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((bool)App.Current.Properties["IsTrial"])
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Hidden;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the license activation button to enabled/disabled
    /// </summary>
    public class SerialKeyActivateButtonStyleConvertor : IMultiValueConverter
    {
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                var oldLicenseSectionVisibility = (Visibility)values[0];
                var newLicenseSectionVisibility = (Visibility)values[1];
                var customerName = values[2]?.ToString();
                var companyName = values[3]?.ToString();

                if (
                    oldLicenseSectionVisibility == Visibility.Visible
                    && !string.IsNullOrEmpty(customerName)
                    && !string.IsNullOrWhiteSpace(companyName)
                )
                {
                    return App.Current.Resources["licenseActivateBtnStyle"] as Style;
                }

                var selectedItem = (SerialKeyType)values[4];
                if (newLicenseSectionVisibility == Visibility.Visible && selectedItem != null)
                    return App.Current.Resources["licenseActivateBtnStyle"] as Style;
            }
            catch { }
            return App.Current.Resources["licenseActivateBtndisabledStyle"] as Style;
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// determines whether name/companyname/product type
    /// should be visible for activating the serial key
    /// </summary>
    public class SerialKeyActivateSectionVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var serialNum = value.ToString();
                var type = parameter.ToString();
                if (string.IsNullOrEmpty(serialNum))
                    return Visibility.Collapsed;
                switch (type)
                {
                    case "0":
                    {
                        var isRegMatch = Regex.IsMatch(
                            serialNum,
                            "[A-Za-z0-9]{2}"
                                + // AA:  product code (2 chars)
                                "[0-9]{3}"
                                + // QYY: quarter/year (3 digits)
                                "[A-Za-z0-9]{2}-"
                                + // CC:  order code (2 chars)
                                "[A-Za-z0-9]{2}-"
                                + // XX:  hash (2 chars)
                                "[0-9]{6}-"
                                + // N6:  serial (6 digits)
                                "[A-Za-z0-9]{2}-"
                                + // DD:  vendor code (2 first chars)
                                "[A-Za-z0-9]{7}$"
                        );
                        if (isRegMatch)
                            return Visibility.Visible;
                        break;
                    }
                    case "1":
                    {
                        if (serialNum.Length != 19 && serialNum.Length != 23)
                            return Visibility.Collapsed;
                        if (UInt64.TryParse(serialNum, out UInt64 res))
                            return Visibility.Visible;
                        if (Regex.IsMatch(serialNum, "^\\d{4}-\\d{4}-\\d{4}-\\d{4}-\\d{3}$"))
                            return Visibility.Visible;
                        break;
                    }
                }
            }
            catch { }
            return Visibility.Collapsed;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// checks wheter the launch icon
    /// in front of a tree item
    /// is to be shown
    /// </summary>
    public class LaunchIconVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var launchExe = value.ToString();
                if (!string.IsNullOrEmpty(launchExe))
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Collapsed;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the viisbility of the success icon
    /// in the activity
    /// </summary>
    public class ActvtyInUninstltnScsVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var actionType = ((int)value).ToString();
                var definedActionTypes = Encoding
                    .UTF8.GetString(System.Convert.FromBase64String(parameter.ToString()))
                    .Split(new char[] { ',' });
                if (definedActionTypes.Contains(actionType))
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Collapsed;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// includes the version details
    /// in the activity
    /// </summary>
    public class ActivityEditionTextConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var activity = (Activity)value;
                if (!string.IsNullOrEmpty(activity.Version))
                {
                    return $"{activity.Edition} {App.Current.Resources["VersionSelNewTxt"].ToString()} {activity.Version}";
                }
                return activity.Edition;
            }
            catch { }
            return string.Empty;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// displaying the install/uninstall etc text
    /// in the activities
    /// </summary>
    public class ActivityActionTextConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                int type = (int)value;
                switch (type)
                {
                    case 1:
                    {
                        return App.Current.Resources["actInstlStr"].ToString();
                    }
                    case 2:
                    {
                        return App.Current.Resources["actuninstlStr"].ToString();
                    }
                    case 3:
                    {
                        return App.Current.Resources["actUpdatedStr"].ToString();
                    }
                    case 4:
                    {
                        return App.Current.Resources["actInstlStr"].ToString();
                    }
                    case 5:
                    {
                        return App.Current.Resources["actLicensedStr"].ToString();
                    }
                    case 6:
                    {
                        return App.Current.Resources["actUnLicensedStr"].ToString();
                    }
                }
            }
            catch { }
            return string.Empty;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// convert the activity date from long to
    /// date string
    /// </summary>
    public class ActivityDateConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var date = new DateTime(long.Parse(value.ToString()));
                return $"{date.Day}/{date.Month}/{date.Year}";
            }
            catch { }
            return string.Empty;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// whether the checkbox will be
    /// visible in the trial tile
    /// </summary>
    public class TrialEditionCheckBoxVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var installationStatus = (EditionInstallationStatus)value;
                if (installationStatus.InstallationState == InstallationStates.IsInstalled)
                    return Visibility.Collapsed;
            }
            catch { }
            return Visibility.Visible;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// displays the Installed text in trial
    /// </summary>
    public class TrialEditionIsInstalledVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var installationStatus = (EditionInstallationStatus)value;
                if (installationStatus.InstallationState == InstallationStates.IsInstalled)
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Collapsed;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// decides the visibility of
    /// install options in the right hand pane
    /// </summary>
    public class EditionOpionsPanelVisibilityConvertor : IMultiValueConverter
    {
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                var installationStatus = (EditionInstallationStatus)values[0];
                var isChecked = (bool)values[1];
                var isRepairChecked = (bool)values[2];
                if (
                    isChecked
                    && installationStatus.InstallationState == InstallationStates.NotInstalled
                )
                    return Visibility.Visible;
                if (
                    isRepairChecked
                    && (
                        installationStatus.InstallationState == InstallationStates.IsInstalled
                        || installationStatus.InstallationState
                            == InstallationStates.IsOlderVersionInstalled
                    )
                )
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Collapsed;
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// decides whether the
    /// Available Version:- text
    /// would be visible in a tile
    /// </summary>
    public class VersionHeaderPanelVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var installationState = (EditionInstallationStatus)value;
                switch (parameter.ToString())
                {
                    case "0":
                    {
                        if (
                            installationState.InstallationState == InstallationStates.IsInstalled
                            || installationState.InstallationState
                                == InstallationStates.IsOlderVersionInstalled
                        )
                            return Visibility.Collapsed;
                        break;
                    }
                    case "1":
                    {
                        if (installationState.InstallationState == InstallationStates.NotInstalled)
                            return Visibility.Collapsed;
                        break;
                    }
                }
            }
            catch { }
            return Visibility.Visible;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// converts the text of the
    /// repair checkbox to repair/update
    /// </summary>
    public class RepairButtonFullTextConvertor : IMultiValueConverter
    {
        /// <summary>
        /// sets text of repair button
        /// Update or repair
        /// Includes the version checking as well
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                var installStatus = ((EditionInstallationStatus)values[0]).InstallationState;
                if (
                    (
                        installStatus == InstallationStates.IsInstalled
                        || installStatus == InstallationStates.IsOlderVersionInstalled
                    )
                    && values[1].ToString() == values[2].ToString()
                )
                    return App.Current.Resources["RepTxt"].ToString();
            }
            catch { }
            return App.Current.Resources["UpdateTxt"].ToString();
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// inverses visibility convertor
    /// </summary>
    public class InverseBooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool booleanValue)
            {
                return booleanValue ? Visibility.Collapsed : Visibility.Visible;
            }
            return Visibility.Visible;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// changes the header of the action in the
    /// actions pane
    /// </summary>
    public class InstallUninstallHeaderTxtConvertor : IMultiValueConverter
    {
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                var isChecked = (bool)values[0];
                var name = values[1]?.ToString();
                var version = values[2]?.ToString();
                var displayText = isChecked
                    ? App.Current.Resources["actionInstlTxt"].ToString()
                    : App.Current.Resources["actionunInstlTxt"].ToString();
                displayText = $"{displayText} {name}";
                if (!isChecked)
                    return displayText;
                displayText = $"{displayText} Version {version}";
                return displayText;
            }
            catch { }
            return string.Empty;
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    public class OptionsPanelVisibilityConvertor : IMultiValueConverter
    {
        /// <summary>
        /// determines the visibility of the options panel
        /// in the full version installation window
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                var selectedView = values[2].ToString();
                if (selectedView != "Install")
                    return Visibility.Collapsed;
                var editions = (ObservableCollection<Edition>)values[0];
                foreach (var edition in editions)
                {
                    var state = edition.InstallationStatus.InstallationState;
                    if (
                        (
                            state == InstallationStates.IsInstalled
                            || state == InstallationStates.IsOlderVersionInstalled
                        ) && (edition.IsRepairChecked)
                    )
                    {
                        return Visibility.Visible;
                    }
                    if (state == InstallationStates.NotInstalled && edition.IsChecked)
                    {
                        return Visibility.Visible;
                    }
                }
            }
            catch { }
            return Visibility.Hidden;
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// changes the color of the text
    /// of the installed version
    /// </summary>
    public class VersionTextColorConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var installState = (EditionInstallationStatus)value;
                if (installState.InstallationState == InstallationStates.NotInstalled)
                    return (SolidColorBrush)(new BrushConverter().ConvertFrom("#FF0000"));
            }
            catch { }
            return (SolidColorBrush)(new BrushConverter().ConvertFrom("#1e1e1e"));
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// determines the color of the extra border of tile in
    /// case of installation
    /// </summary>
    public class TileExtraBorderColorConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var installStatus = (EditionInstallationStatus)value;
                if (installStatus.InstallationState == InstallationStates.IsInstalled)
                    return (SolidColorBrush)(new BrushConverter().ConvertFrom("#000000"));
            }
            catch { }
            return (SolidColorBrush)(new BrushConverter().ConvertFrom("#00FFFFFF"));
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// <summary>
    /// sets the visibility of contents of the various sections
    /// in the fullversion window
    /// </summary>
    public class FullVersionContentVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var actionName = parameter.ToString();
                var selectedActionName = (string)value;
                if (actionName == selectedActionName)
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Hidden;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// displays the feature in tree node
    /// </summary>
    public class FeatureVisiblityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((bool)value)
                    return Visibility.Collapsed;
            }
            catch { }
            return Visibility.Visible;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// changes the color of the footer
    /// </summary>
    public class FooterBackgroundConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (!(bool)value)
                    return new SolidColorBrush(
                        (Media.Color)Media.ColorConverter.ConvertFromString("#FBFBFB")
                    );
            }
            catch { }
            return new SolidColorBrush(
                (Media.Color)Media.ColorConverter.ConvertFromString("#FFFFFF")
            );
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the visibility of the
    /// text above the progress bar
    /// </summary>
    public class ProgressTextVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((bool)value)
                    return Visibility.Collapsed;
            }
            catch { }
            return Visibility.Visible;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// enables/ disables the close button
    /// </summary>
    public class CloseButtonEnabledConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (!(bool)value)
                    return App.Current.Resources["closeBtnDisabledStyle"] as Style;
            }
            catch { }
            return App.Current.Resources["closeBtnStyle"] as Style;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// converts the text of the
    /// repair checkbox to repair/update
    /// </summary>
    public class RepairButtonTextConvertor : IValueConverter
    {
        /// <summary>
        /// sets text of repair button
        /// Update or repair
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var installStatus = ((EditionInstallationStatus)value).InstallationState;
                if (installStatus == InstallationStates.IsInstalled)
                    return App.Current.Resources["RepTxt"].ToString();
            }
            catch { }
            return App.Current.Resources["UpdateTxt"].ToString();
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// enableing and disabling
    /// close button
    /// in the log popup
    /// </summary>
    public class LogCloseEnabledConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var result = (bool)value;
                if (result)
                    return App.Current.Resources["actionBtnStyle"] as Style;
            }
            catch { }
            return App.Current.Resources["actionBtnDisabledStyle"] as Style;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// converts the color of the log text
    /// if fail or success
    /// </summary>
    public class LogMessageTextColorConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var log = (Log)value;
                if (!log.Result)
                    return System.Windows.Media.Brushes.Red;
            }
            catch { }
            return System.Windows.Media.Brushes.Black;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// changes the log message if error
    /// </summary>
    public class LogMessageTextConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var log = (Log)value;
                if (log.Result)
                    return $"{log.LogText} Success!!!";
                return $"{log.LogText} failure!!! {log.Error}";
            }
            catch { }
            return string.Empty;
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// determines the background color of the progressbar
    /// would be red when aborted
    /// </summary>
    public class ProgressBarBackGroundConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((bool)value)
                {
                    return (SolidColorBrush)(new BrushConverter().ConvertFrom("#FF2700"));
                }
            }
            catch { }
            return (SolidColorBrush)(new BrushConverter().ConvertFrom("#005FB8"));
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// determines the visibility of the success/fail button
    /// will be visible only when not aborted
    /// </summary>
    public class NonAbortPanelVisibilityConvertor : IMultiValueConverter
    {
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                var isUpdateComplete = (bool)values[0];
                var isAborted = (bool)values[1];
                if (isUpdateComplete && !isAborted)
                {
                    return Visibility.Visible;
                }
            }
            catch { }
            return Visibility.Hidden;
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the visibility of the successbutton
    /// </summary>
    public class ErrorButtonVisibiltyConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((bool)value)
                    return Visibility.Collapsed;
            }
            catch { }
            return Visibility.Visible;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the visibility of the successbutton
    /// </summary>
    public class SuccessButtonVisibiltyConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((bool)value)
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Collapsed;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the progress bar of only the updatable version to be true
    /// </summary>
    public class InstallProgressVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((bool)value)
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Collapsed;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// enable/disable install checkbox based on repair check
    /// </summary>
    public class InstallCheckBoxStyleConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((bool)value)
                    return App.Current.Resources["checkboxDisabledStyle"] as Style;
            }
            catch { }
            return App.Current.Resources["checkboxStyle"] as Style;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// sets the style for the proceed button
    /// </summary>
    public class InstallButtonTypeConvertor : IMultiValueConverter
    {
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            var isTrial = parameter?.ToString();
            try
            {
                var editions = (ObservableCollection<Edition>)values[0];
                foreach (var edition in editions)
                {
                    if (isTrial == "IsTrial")
                    {
                        if (
                            (
                                edition.InstallationStatus.InstallationState
                                == InstallationStates.IsInstalled
                            ) && (!edition.IsChecked || edition.IsRepairChecked)
                        )
                        {
                            return App.Current.Resources["actionBtnStyle"] as Style;
                        }
                    }
                    if (
                        (
                            edition.InstallationStatus.InstallationState
                                == InstallationStates.IsInstalled
                            || edition.InstallationStatus.InstallationState
                                == InstallationStates.IsOlderVersionInstalled
                        ) && (!edition.IsChecked || edition.IsRepairChecked)
                    )
                    {
                        return App.Current.Resources["actionBtnStyle"] as Style;
                    }
                    if (
                        edition.InstallationStatus.InstallationState
                            == InstallationStates.NotInstalled
                        && edition.IsChecked
                    )
                    {
                        return App.Current.Resources["actionBtnStyle"] as Style;
                    }
                }
            }
            catch { }
            return App.Current.Resources["actionBtnDisabledStyle"] as Style;
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// determines the background color of the tile based on installation
    /// </summary>
    public class TileBackGroundColorConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var installStatus = (EditionInstallationStatus)value;
                if (installStatus.InstallationState == InstallationStates.IsInstalled)
                    return System.Drawing.Color.Black;
            }
            catch { }
            return System.Drawing.Color.White;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// shows the extra border only when the edition is installed
    /// </summary>
    public class AdditionalBorderVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var installStatus = (EditionInstallationStatus)value;
                if (installStatus.InstallationState == InstallationStates.IsInstalled)
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Hidden;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// displaying the top checkbox only when an edition is installed
    /// </summary>
    public class InstallationCheckConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var installStatus = (EditionInstallationStatus)value;
                if (installStatus.InstallationState == InstallationStates.IsInstalled)
                    return true;
            }
            catch { }
            return false;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            return value;
        }
    }

    /// <summary>
    /// Determines whether the repair checkbox is visible or not
    /// </summary>
    public class RepairVisibilityConvertor : IMultiValueConverter
    {
        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                var isChecked = (bool)values[0];
                var installStatus = (EditionInstallationStatus)values[1];
                if (
                    (
                        (installStatus.InstallationState == InstallationStates.IsInstalled)
                        || (
                            installStatus.InstallationState
                            == InstallationStates.IsOlderVersionInstalled
                        )
                    ) && isChecked
                )
                    return Visibility.Visible;
            }
            catch { }
            return Visibility.Collapsed;
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    public class ProgressTextColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                int progress = (int)value;
                if (progress > 85)
                    return System.Drawing.Brushes.White;
            }
            catch { }
            return System.Drawing.Brushes.Black;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// changes the text to include %
    /// if aborted just adds the word aborted
    /// </summary>
    public class ProgressTextConverter : IMultiValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int progress = (int)value;
            return progress + " %";
        }

        public object Convert(
            object[] values,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            try
            {
                var percentage = (int)values[0];
                var isAborted = (bool)values[1];
                if (isAborted)
                    return App.Current.Resources["isAbortedStr"].ToString();
                return $"{percentage}%";
            }
            catch { }
            return string.Empty;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }

        public object[] ConvertBack(
            object value,
            Type[] targetTypes,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    public class MaxButtonConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if ((WindowState)value == WindowState.Maximized)
            {
                return App.Current.Resources["restoreBtnStyle"] as Style;
            }
            return App.Current.Resources["maxBtnStyle"] as Style;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    public class SpinnerVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if ((bool)value)
                return Visibility.Visible;
            return Visibility.Hidden;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    public class MainContentVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if ((bool)value)
                return Visibility.Hidden;
            return Visibility.Visible;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }

    public class ProgressVisibilityConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if ((int)value == 0)
                return Visibility.Hidden;
            return Visibility.Visible;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture
        )
        {
            throw new NotImplementedException();
        }
    }
}
