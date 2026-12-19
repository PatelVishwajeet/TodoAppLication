// ====== Settings ======
const API_URL = "http://localhost:5287/api/todos";

// ====== Page elements ======
const form = document.getElementById("todo-form");
const formTitle = document.getElementById("form-title");
const todoIdInput = document.getElementById("todo-id");
const titleInput = document.getElementById("title");
const descriptionInput = document.getElementById("description");
const priorityInput = document.getElementById("priority");
const dueDateInput = document.getElementById("dueDate");
const isCompletedInput = document.getElementById("isCompleted");
const completedWrapper = document.getElementById("completed-wrapper");
const submitBtn = document.getElementById("submit-btn");
const cancelBtn = document.getElementById("cancel-btn");
const messageBox = document.getElementById("message");
const todoList = document.getElementById("todo-list");
const emptyText = document.getElementById("empty");
const statsText = document.getElementById("stats");

// ====== Helper: show a message for 3 seconds ======
function showMessage(text, isError = false) {
  messageBox.textContent = text;
  messageBox.className = isError ? "message error" : "message";
  messageBox.hidden = false;
  setTimeout(() => (messageBox.hidden = true), 3000);
}

// ====== Helper: call the API ======
async function request(url, options = {}) {
  const response = await fetch(url, {
    headers: { "Content-Type": "application/json" },
    ...options
  });

  if (!response.ok) {
    let errorText = `Error ${response.status}`;
    try {
      const data = await response.json();
      errorText = data.message || data.title || errorText;
    } catch { /* no JSON body */ }
    throw new Error(errorText);
  }

  if (response.status === 204) return null; // No Content (after delete)
  return response.json();
}

// ====== Helper: make text safe to show in HTML ======
function escapeHtml(text) {
  const div = document.createElement("div");
  div.textContent = text ?? "";
  return div.innerHTML;
}



// ====== FEATURE: Get / View tasks ======
async function loadTodos() {
  try {
    const todos = await request(API_URL);
    renderTodos(todos);
    loadStats();
  } catch (error) {
    showMessage("Could not load tasks. Is the API running? (" + error.message + ")", true);
  }
}

function renderTodos(todos) {
  todoList.innerHTML = "";
  emptyText.hidden = todos.length > 0;

  todos.forEach(todo => {
    const li = document.createElement("li");
    li.className = "todo-item" + (todo.isCompleted ? " done" : "");
    li.dataset.id = todo.id;

    const dueText = todo.dueDate
      ? "Due: " + new Date(todo.dueDate).toLocaleDateString()
      : "No due date";

    li.innerHTML = `
      <input type="checkbox" class="toggle" ${todo.isCompleted ? "checked" : ""} title="Mark done / not done">
      <div class="todo-content">
        <div class="todo-title">${escapeHtml(todo.title)}</div>
        ${todo.description ? `<div class="todo-desc">${escapeHtml(todo.description)}</div>` : ""}
        <div class="todo-meta">
          <span class="badge ${escapeHtml(todo.priority)}">${escapeHtml(todo.priority)}</span>${dueText}
        </div>
      </div>
      <div class="actions">
        <button class="small edit-btn">Edit</button>
        <button class="small danger delete-btn">Delete</button>
      </div>`;

    todoList.appendChild(li);
  });
}

async function loadStats() {
  try {
    const stats = await request(`${API_URL}/stats`);
    statsText.textContent = `Total: ${stats.total} · Done: ${stats.completed} · Pending: ${stats.pending}`;
  } catch {
    statsText.textContent = "";
  }
}

// Load tasks when the page opens
loadTodos();



// ====== FEATURE: Add a task ======
function getFormData() {
  return {
    title: titleInput.value.trim(),
    description: descriptionInput.value.trim() || null,
    isCompleted: isCompletedInput.checked,
    priority: priorityInput.value,
    dueDate: dueDateInput.value || null
  };
}

function resetForm() {
  form.reset();
  todoIdInput.value = "";
}

async function addTodo(data) {
  return request(API_URL, {
    method: "POST",
    body: JSON.stringify(data)
  });
}

form.addEventListener("submit", async (event) => {
  event.preventDefault(); // stop the page from reloading

  const data = getFormData();
  if (!data.title) {
    showMessage("Please enter a task title", true);
    return;
  }

  try {
    await addTodo(data);
    showMessage("Task added!");
    resetForm();
    loadTodos();
  } catch (error) {
    showMessage("Could not add task: " + error.message, true);
  }
});