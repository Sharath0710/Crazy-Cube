using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.IO;

public class SignUpManager : MonoBehaviour
{
    public TMP_InputField usernameInputField;
    public TMP_InputField emailInputField;
    public TMP_InputField passwordInputField;
    public TMP_InputField confirmPasswordInputField; // Second password input field
    public Button SignUpButton;
    private string filePath;

    [System.Serializable]
    public class User
    {
        public string username;
        public string email;
        public string password;
    }

    [System.Serializable]
    public class UserList
    {
        public List<User> Users = new List<User>(); // Match JSON key "Users"
    }

    private UserList userList;

    void Start()
    {
        filePath = Path.Combine(Application.streamingAssetsPath, "credentials.json");
        LoadUserData();

        SignUpButton.onClick.AddListener(OnCreateAccount);
    }

    void LoadUserData()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            userList = JsonUtility.FromJson<UserList>(json);
        }
        else
        {
            userList = new UserList();
        }
    }

    void SaveUserData()
    {
        string json = JsonUtility.ToJson(userList, true);
        File.WriteAllText(filePath, json);
    }

    void OnCreateAccount()
    {
        string username = usernameInputField.text.Trim();
        string email = emailInputField.text.Trim().ToLower();
        string password = passwordInputField.text.Trim();
        string confirmPassword = confirmPasswordInputField.text.Trim();

        // Check if the email already exists
        if (userList.Users.Exists(u => u.email == email))
        {
            Debug.Log("Sign up failed: Email already exists");
            return;
        }

        // Check if passwords match
        if (password != confirmPassword)
        {
            Debug.Log("Sign up failed: Passwords do not match");
            return;
        }

        // Create and add the new user
        User newUser = new User { username = username, email = email, password = password };
        userList.Users.Add(newUser);
        SaveUserData();

        Debug.Log("Account created successfully");
        // Redirect to login scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("LoginScene");
    }
}
