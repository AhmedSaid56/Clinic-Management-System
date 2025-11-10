using ClinicBusinessLayer;
using System;
using System.IO;
using System.Windows.Forms;

namespace Clinic.GlobalClasses
{
    /// <summary>
    /// Provides utility methods for performing common file, folder, and GUID operations 
    /// used across the clinic management system.
    /// </summary>
    /// <remarks>
    /// This class centralizes helper functions such as folder creation, GUID generation, 
    /// and image file management. It also includes integrated error logging to ensure 
    /// reliability and maintainability.
    /// </remarks>
    public static class clsUtil
    {
        /// <summary>
        /// Creates a folder if it does not already exist at the specified path.
        /// </summary>
        /// <param name="folderPath">The full path of the folder to check or create.</param>
        /// <returns>
        /// <see langword="true"/> if the folder exists or was successfully created; 
        /// otherwise, <see langword="false"/> if an error occurred.
        /// </returns>
        /// <remarks>
        /// If folder creation fails, the method logs the exception in the system error log 
        /// and shows a user-friendly error message.
        /// <para>Example:</para>
        /// <code>
        /// bool created = clsUtil.CreateFolderIfDoesNotExit(@"C:\Clinic-People-Images\");
        /// </code>
        /// </remarks>
        public static bool CreateFolderIfDoesNotExit(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                try
                {
                    Directory.CreateDirectory(folderPath);
                    return true;
                }
                catch (Exception ex)
                {
                    clsErrorSystemLog errorSystemLog = new clsErrorSystemLog
                    (
                        clsGlobal.currentUser.UserID,
                        "clsUtil",
                        "CreateFolderIfDoesNotExit",
                        ex.Message.ToString(),
                        ex.GetType().ToString()
                    );

                    clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);

                    MessageBox.Show("Error creating folder, please contact support.");
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Generates a new globally unique identifier (GUID) as a string.
        /// </summary>
        /// <returns>A string representing the newly generated GUID.</returns>
        /// <remarks>
        /// GUIDs are often used to generate unique file names or identifiers that 
        /// prevent collisions in storage or databases.
        /// <para>Example:</para>
        /// <code>
        /// string uniqueID = clsUtil.GenerateGUID();
        /// </code>
        /// </remarks>
        public static string GenerateGUID()
        {
            Guid newGUID = Guid.NewGuid();
            return newGUID.ToString();
        }

        /// <summary>
        /// Replaces a given file name with a new one generated using a GUID while keeping the same file extension.
        /// </summary>
        /// <param name="sourceFile">The original file path (used to extract the extension).</param>
        /// <returns>
        /// A new file name consisting of a GUID and the original file's extension.
        /// </returns>
        /// <remarks>
        /// This method is useful for ensuring unique file names when saving user-uploaded files.
        /// <para>Example:</para>
        /// <code>
        /// string newFileName = clsUtil.ReplaceFileNameWithGUID(@"C:\Images\photo.png");
        /// // Output example: "3f2504e0-4f89-11d3-9a0c-0305e82c3301.png"
        /// </code>
        /// </remarks>
        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            FileInfo fileInfo = new FileInfo(sourceFile);
            string ex = fileInfo.Extension;
            return GenerateGUID() + ex;
        }

        /// <summary>
        /// Copies an image file to the clinic's designated images folder and assigns it a unique name.
        /// </summary>
        /// <param name="sourceFile">
        /// A reference to the original image file path. 
        /// This parameter will be updated with the new destination path after the copy operation.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the image was copied successfully; otherwise, <see langword="false"/>.
        /// </returns>
        /// <remarks>
        /// The method ensures the destination folder exists, generates a unique file name, 
        /// and logs any exceptions that occur during the copy process.
        /// <para>Example:</para>
        /// <code>
        /// string imagePath = @"C:\Temp\profile.png";
        /// if (clsUtil.CopyImageToProjetcImagesFolder(ref imagePath))
        /// {
        ///     // imagePath now contains the new path in the project images folder.
        /// }
        /// </code>
        /// </remarks>
        public static bool CopyImageToProjetcImagesFolder(ref string sourceFile)
        {
            string destinationFolder = @"C:\Clinic-People-Images\";

            if (!CreateFolderIfDoesNotExit(destinationFolder))
            {
                return false;
            }

            string destinationFile = destinationFolder + ReplaceFileNameWithGUID(sourceFile);

            try
            {
                File.Copy(sourceFile, destinationFile, true);
            }
            catch (Exception ex)
            {
                clsErrorSystemLog errorSystemLog = new clsErrorSystemLog
                (
                    clsGlobal.currentUser.UserID,
                    "clsUtil",
                    "CopyImageToProjetcImagesFolder",
                    ex.Message.ToString(),
                    ex.GetType().ToString()
                );

                clsErrorSystemLog.AddNewErrorSystemLog(errorSystemLog);

                MessageBox.Show("Error saving the image, please contact support.");
                return false;
            }

            sourceFile = destinationFile;
            return true;
        }
    }
}
